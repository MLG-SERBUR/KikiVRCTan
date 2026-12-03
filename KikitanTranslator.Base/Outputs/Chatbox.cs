using BuildSoft.VRChat.Osc;
using BuildSoft.VRChat.Osc.Chatbox;
using KikitanTranslator.Utility;
using Serilog;

namespace KikitanTranslator.Base.Outputs;

public class Chatbox : IOutput
{
    // FORK: the writer name, for the debug typing log — "manual" (Send
    // box) vs "mic" (speech pipeline). The indicator is one shared bool
    // in VRChat with two independent writers; the log tags which one sent
    // each value so a stuck indicator can be traced to its writer.
    private readonly string _name;

    // FORK: VRChat listens on UDP 9000, hardcoded on their end and not
    // configurable. The old configurable port only served to silently break
    // the chatbox, so it is fixed here.
    public Chatbox(string name = "")
    {
        OscConnectionSettings.SendPort = 9000;
        _name = name;
    }
    
    public void Send(string recognized, string translated, bool final)
    {
        try
        {
            // FORK: no typing indicator here. Typing is driven by MainForm
            // keystrokes (Send box, via SetTyping) and by Kikitan mic
            // interims/finals (via the onTyping callback) — never by a send,
            // so a typed send can't re-trigger it and a failed translation
            // can't leave it stuck on (Kikitan clears it on every mic-final
            // exit, including failure).
            if (!final && !AppConfig.ConfigObject.SendWithoutWaitingForFinish) return;
            
            if (AppConfig.ConfigObject.SpeechToTextOnly) OscChatbox.SendMessage(recognized, true);
            else if (AppConfig.ConfigObject.TranslationOnly) OscChatbox.SendMessage(translated, true);
            else OscChatbox.SendMessage(FormatMessage(recognized, translated), true);
            Log.Debug($"[OSC]  Chatbox send completed: final={final}, sourceChars={recognized.Length}, translationChars={translated.Length}");
        } catch (Exception e)
        {
            Log.Error($"[OSC]  Error sending OSC message! Reason: {e}");
        }
    }

    // FORK: typing indicator on its own, with no message attached. Used
    // while the user is composing in the Send text box, including when the
    // engine never started (chatbox is plain OSC, no pipeline needed).
    public void SetTyping(bool typing)
    {
        try
        {
            OscChatbox.SetIsTyping(typing);
            // FORK: debug log for a stuck typing indicator — one line per
            // send, tagged with the writer, so the log shows the exact
            // interleaving of manual and speech true/false. Gated by the
            // setting (spammy during active use).
            if (AppConfig.ConfigObject.DebugTypingLogs)
                Log.Debug($"[OSC] Typing: {typing} via {_name}");
        }
        catch (Exception e)
        {
            Log.Error($"[OSC]  Error setting typing indicator! Reason: {e}");
        }
    }

    // FORK: verbatim send — the message goes out exactly as given, with no
    // translation and no "(original)" suffix. Used for typed text when
    // "translate my speech" is off: the Send box is a plain chatbox then.
    public void SendVerbatim(string text)
    {
        try
        {
            OscChatbox.SendMessage(text, true);
            Log.Debug($"[OSC]  Chatbox verbatim send completed: chars={text.Length}");
        }
        catch (Exception e)
        {
            Log.Error($"[OSC]  Error sending OSC message! Reason: {e}");
        }
    }

    // FORK: in the chatbox, inline parentheses around RTL text break the bidi
    // ordering. When either side is RTL, put the transcription on its own
    // line instead, no parentheses.
    private static string FormatMessage(string recognized, string translated)
        => IsRtl(recognized) || IsRtl(translated)
            ? $"{translated}\n{recognized}"
            : $"{translated} ({recognized})";

    private static bool IsRtl(string text) => text.Any(c => c is >= '\u0590' and <= '\u08FF');

    public bool IsDelayed() => true;
}