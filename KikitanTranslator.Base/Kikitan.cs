using System.Threading;
using KikitanTranslator.Base.Outputs;
using KikitanTranslator.Base.Translators;
using KikitanTranslator.Recognizers;
using KikitanTranslator.Utility;
using Serilog;

namespace KikitanTranslator.Base;

public class Kikitan : IDisposable
{
    private IRecognizer _recognizer;
    private ITranslator _translator;
    private IErrorHandler _errorHandler;
    private List<IOutput> _outputs = [];

    private List<string[]> _queue = [];
    private readonly object _queueLock = new object();

    private bool _running;
    private bool _isLoopback;
    // FORK: optional gate checked at recognition time (not send time).
    // Used for mic-mute: closing the gate mid-utterance cuts the utterance
    // off at the last interim that passed the gate, instead of letting the
    // recognizer's later final (which may include speech after the mute)
    // through.
    private readonly Func<bool>? _shouldProcess;
    // FORK: true once an interim result passes the gate for the current
    // utterance. Last interim that passed the gate; _cutOff suppresses the
    // cut-off utterance's later final, which would otherwise duplicate the
    // cut-off send or include post-mute speech.
    private bool _utteranceStarted;
    private string _lastInterim = "";
    private bool _cutOff;
    // FORK: true once any interim for the current utterance arrived while
    // the gate was closed. A final for muted-period audio can arrive after
    // the gate reopens (unmute) — the gate check at final time would pass
    // it — so this flag, not the current gate state, decides whether the
    // final goes out. Cleared only by an interim that passes the gate
    // (a clean utterance starting after the reopen), never by a final:
    // Groq sends an empty final at speech-end before the real transcript
    // final, and that empty final must not clear it.
    private bool _utteranceMuted;
    // FORK: set by ManualTranslate. Typed text is an explicit user action,
    // not mic input, so it bypasses the mute gate and leaves mic utterance
    // state (including a pending cut-off suppression) untouched.
    private bool _manualBypass;
    // FORK: speech typing indicator callback (mic pipeline only, wired by
    // AppEngine to the Chatbox). True on mic interims, false the moment a
    // mic final arrives — before translation, so a slow translator can't
    // hold the indicator — and on a 3s interim-idle timeout if the final
    // is late (noisy room keeping the turn alive). Manual (typed) finals
    // never touch it; MainForm owns typed typing.
    private readonly Action<bool>? _onTyping;
    // FORK: speech typing idle timeout (see _onTyping). Bing only ends a
    // turn — and only then does the final clear typing — after silence, so
    // in a noisy room the turn can stay alive long after the user stopped
    // speaking. No mic interim for 3s means the user stopped; clear the
    // indicator now. The later final clears again (idempotent).
    private DateTime _lastMicInterimAt = DateTime.MinValue;
    private bool _speechTypingOn;
    private Timer? _typingIdleTimer;

    // FORK: debug log for a stuck typing indicator — reason lines at the
    // speech state transitions, gated by the setting (see AppConfig).
    // The choke-point line in Chatbox.SetTyping is ground truth for what
    // went out; these explain why.
    private static void LogTypingDebug(string message)
    {
        if (AppConfig.ConfigObject.DebugTypingLogs)
            Log.Debug($"[OSC] Typing: {message}");
    }
    
    public event OnRecognizerStatus? OnRecognizerStatusChanged;

    public Kikitan(IRecognizer recognizer, ITranslator translator, IErrorHandler errorHandler, bool loopback, Func<bool>? shouldProcess = null, Action<bool>? onTyping = null)
    {
        _recognizer = recognizer;
        _translator = translator;
        _errorHandler = errorHandler;
        _shouldProcess = shouldProcess;
        _onTyping = onTyping;

        recognizer.OnRecognitionReceived += OnRecognition;
        recognizer.OnRecognizerStatusChanged += OnRecognizerStatus;
        
        _isLoopback = loopback;
        
        Log.Information($"[KKTN] Kikitan is starting up: desktop={_isLoopback}, recognizer={_recognizer.GetType().Name}, translator={_translator.GetType().Name}");
    }

    public void AddOutput(IOutput output) => _outputs.Add(output);

    public void Start()
    {
        _recognizer.Start(_isLoopback ? AppConfig.ConfigObject.TargetLanguage : AppConfig.ConfigObject.SourceLanguage, _errorHandler);
        _running = true;
        Log.Information($"[KKTN] Recognizer start result: desktop={_isLoopback}, status={_recognizer.Status()}");

        _typingIdleTimer?.Dispose();
        _typingIdleTimer = new Timer(_ => CheckSpeechTypingIdle(), null, 500, 500);

        Task.Run(QueueWorker);
    }

    public void Stop()
    {
        _recognizer.Stop();
        _running = false;
        StopSpeechTyping();

        Log.Information("[KKTN] Kikitan has stopped");
    }

    private void OnRecognition(string text, bool final)
    {
        if (final) Log.Debug($"[KKTN] Final recognition received: desktop={_isLoopback}, chars={text.Length}, running={_running}");
        // FORK: gate logic. Interim results passing the gate mark the utterance
        // as started and update the last good interim. The first interim after
        // the gate closes cuts the utterance off: the last good interim is
        // finalized immediately (mute = done talking) and the recognizer's
        // later final for that utterance is suppressed, so speech after the
        // mute never rides along in it. Any interim arriving while the gate
        // is closed also marks the utterance muted (_utteranceMuted): its
        // final is dropped even if it arrives after the gate reopens, so
        // audio captured while muted (e.g. someone else's voice echoing
        // into the mic) can never leak out on unmute. An interim after the
        // gate reopens starts a new utterance, even if the recognizer has
        // not segmented yet. Utterances that never passed the gate are
        // still dropped.
        bool gateOpen = _shouldProcess == null || _shouldProcess();
        bool isManual = false;
        if (!final)
        {
            if (_cutOff)
            {
                if (!gateOpen)
                {
                    _utteranceMuted = true;
                    Log.Debug($"[KKTN] Recognition dropped by gate: desktop={_isLoopback}, final={final}");
                    return;
                }
                _cutOff = false;
                _utteranceMuted = false;
                _utteranceStarted = true;
                if (text.Length > 0) _lastInterim = text;
            }
            else if (gateOpen)
            {
                _utteranceMuted = false;
                _utteranceStarted = true;
                if (text.Length > 0) _lastInterim = text;
            }
            else if (_utteranceStarted)
            {
                _cutOff = true;
                _utteranceMuted = true;
                _utteranceStarted = false;
                var cutoff = _lastInterim;
                _lastInterim = "";
                if (cutoff.Length > 0)
                {
                    Log.Debug($"[KKTN] Utterance cut off by gate: desktop={_isLoopback}, chars={cutoff.Length}");
                    ProcessFinal(cutoff);
                }
                else Log.Debug($"[KKTN] Utterance cut off by gate with no interim to finalize: desktop={_isLoopback}");
                return;
            }
            else
            {
                _utteranceMuted = true;
                Log.Debug($"[KKTN] Recognition dropped by gate: desktop={_isLoopback}, final={final}");
                return;
            }
        }
        else
        {
            isManual = _manualBypass;
            _manualBypass = false;
            if (!isManual)
            {
                if (_cutOff)
                {
                    _cutOff = false;
                    Log.Debug($"[KKTN] Final suppressed after gate cut-off: desktop={_isLoopback}");
                    return;
                }
                if (_utteranceMuted)
                {
                    // FORK: the utterance's audio was captured while the gate
                    // was closed — drop the final even though the gate is open
                    // now. Do not clear the flag here: Groq sends an empty
                    // final at speech-end before the real transcript final,
                    // and that empty final must not clear it. Only an interim
                    // passing the gate (a clean utterance after the reopen)
                    // clears it.
                    Log.Debug($"[KKTN] Final dropped: utterance was muted: desktop={_isLoopback}");
                    return;
                }
                if (!_utteranceStarted && !gateOpen)
                {
                    Log.Debug($"[KKTN] Recognition dropped by gate: desktop={_isLoopback}, final={final}");
                    return;
                }
                _utteranceStarted = false;
                _lastInterim = "";
            }
        }
        if (!final)
        {
            // FORK: mic interims mean the user is speaking — show the typing
            // indicator. Desktop (incoming) interims never drive it, and
            // gate-dropped interims return above without reaching here.
            if (!_isLoopback)
            {
                _onTyping?.Invoke(true);
                _lastMicInterimAt = DateTime.UtcNow;
                _speechTypingOn = true;
                LogTypingDebug("mic interim -> true");
            }
            if (AppConfig.ConfigObject.Recognizer == 2)
            {
                foreach (var output in _outputs)
                {
                    output.Send(text.Split("|")[0], text.Split("|")[1], false);
                }
            }
            else
            {
                foreach (var output in _outputs)
                {
                    output.Send(text, "", false);
                }
            }
            return;
        }

        ProcessFinal(text, isManual);
    }

    private void ProcessFinal(string text, bool manual = false)
    {
        // FORK: the user stopped speaking the moment the final arrives, so
        // clear the typing indicator now — before the blocking translation
        // below. A slow translator must not hold the indicator.
        ClearSpeechTyping(manual);
        // FORK: manual text is plain typed text, not a Gemini recognizer
        // "input|output" pair, so it always goes through the translator even
        // when the Gemini recognizer is selected (which otherwise forwards
        // its own already-translated output and would split-crash on "|").
        if (!manual && AppConfig.ConfigObject.Recognizer == 2)
        {
            foreach (var output in _outputs)
            {
                output.Send(text.Split("|")[0], text.Split("|")[1], true);
            }

            return;
        }

        foreach (var output in _outputs)
        {
            output.Send(text, "", false);
        }

        if (text.Length == 0) return;

        try
        {
            var translationTimer = System.Diagnostics.Stopwatch.StartNew();
            Log.Debug($"[KKTN] Translation started: desktop={_isLoopback}, translator={_translator.GetType().Name}, chars={text.Length}, transcriptionOnly={AppConfig.ConfigObject.SpeechToTextOnly}");
            var translated = AppConfig.ConfigObject.SpeechToTextOnly ? "" : _isLoopback ? _translator.Translate(text, AppConfig.ConfigObject.TargetLanguage, AppConfig.ConfigObject.SourceLanguage) : _translator.Translate(text, AppConfig.ConfigObject.SourceLanguage, AppConfig.ConfigObject.TargetLanguage);
        
            Log.Debug($"[KKTN] Translation completed: desktop={_isLoopback}, elapsedMs={translationTimer.ElapsedMilliseconds}, resultChars={translated?.Length}, hasResult={translated != null}");
            if (translated == null) Log.Warning($"[KKTN] No translation result; final output skipped: desktop={_isLoopback}");
            if (translated != null)
            {
                lock (_queueLock)
                {
                    _queue.Add([text, translated]);
                    Log.Debug($"[KKTN] Translation queued: desktop={_isLoopback}, depth={_queue.Count}");
                }
            
                foreach (var output in _outputs.Where(v => !v.IsDelayed())) output.Send(text, translated, true);
            }
        }
        catch (Exception e)
        {
            Log.Error(e, $"[KKTN] Translation/output processing failed: desktop={_isLoopback}");
            
            _errorHandler.OnError($"Error while translating: {e.Message}");
        }
    }

    // FORK: mic finals clear the speech typing indicator up front, before
    // translation — a slow translator must not hold it — and the idle
    // timeout covers finals that never arrive. Manual (typed) finals never
    // touch it; MainForm owns typed typing.
    private void ClearSpeechTyping(bool manual)
    {
        if (manual || _isLoopback) return;
        _speechTypingOn = false;
        _onTyping?.Invoke(false);
        LogTypingDebug("mic final -> false");
    }

    // FORK: speech typing idle timeout (see _lastMicInterimAt). No mic
    // interim for 3s means the user stopped speaking, even if Bing has
    // not ended the turn yet — clear the indicator now instead of waiting
    // for the final. Runs on a thread-pool timer; the later final clears
    // again, so a stale fire is harmless.
    private void CheckSpeechTypingIdle()
    {
        if (!_speechTypingOn || _onTyping == null) return;
        if (DateTime.UtcNow - _lastMicInterimAt > TimeSpan.FromSeconds(3))
        {
            _speechTypingOn = false;
            _onTyping(false);
            LogTypingDebug("mic 3s idle -> false");
        }
    }

    // FORK: engine stop/dispose must not leave the indicator on — the
    // final that would have cleared it never arrives.
    private void StopSpeechTyping()
    {
        _typingIdleTimer?.Dispose();
        _typingIdleTimer = null;
        if (_speechTypingOn)
        {
            _speechTypingOn = false;
            _onTyping?.Invoke(false);
            LogTypingDebug("mic stop/dispose -> false");
        }
    }

    private void OnRecognizerStatus(RecognizerStatus status) => OnRecognizerStatusChanged?.Invoke(status);

    private async void QueueWorker()
    {
        while (_running)
        {
            if (_queue.Count == 0)
            {
                await Task.Delay(50);
                
                continue;
            }

            lock (_queueLock)
            {
                var texts = _queue.First();
                _queue.RemoveAt(0);
            
                Log.Debug($"[KKTN] Processing delayed output: desktop={_isLoopback}, remaining={_queue.Count}, sourceChars={texts[0].Length}, translationChars={texts[1].Length}");
            
                foreach (var output in _outputs.Where(v => v.IsDelayed())) output.Send(texts[0], texts[1], true);
                // FORK: no artificial per-char delay; send ASAP. Typing is
                // driven by Kikitan (interim = true, mic final = false);
                // Chatbox.Send itself does not touch it.
            }
        }
    }

    public void ManualTranslate(string text)
    {
        _manualBypass = true;
        OnRecognition(text, true);
    }

    public void Dispose()
    {
        _running = false;
        StopSpeechTyping();
        _recognizer.Dispose();
        _translator.Dispose();
    }
}