using System.ComponentModel;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;

namespace KikitanTranslator.Utility;

public class ConfigObject : INotifyPropertyChanged
{
    [JsonProperty("quickstart_viewed")] private bool _quickstartViewed;

    [JsonIgnore]
    public bool QuickstartViewed
    {
        get => _quickstartViewed;
        set
        {
            if (_quickstartViewed != value)
            {
                _quickstartViewed = value;
                OnPropertyChanged();
            }
        }
    }
    
    [JsonProperty("language")] private string _language = "en";

    [JsonIgnore]
    public string Language
    {
        get => _language;
        set
        {
            if (_language != value)
            {
                _language = value;
                OnPropertyChanged();
            }
        }
    }
    [JsonProperty("last_version")] private string _lastVersion = "en";

    [JsonIgnore]
    public string LastVersion
    {
        get => _lastVersion;
        set
        {
            if (_lastVersion != value)
            {
                _lastVersion = value;
                OnPropertyChanged();
            }
        }
    }
    
    [JsonProperty("source_language")] private string _sourceLanguage = "en";

    [JsonIgnore]
    public string SourceLanguage
    {
        get => _sourceLanguage;
        set
        {
            if (_sourceLanguage != value)
            {
                _sourceLanguage = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("target_language")] private string _targetLanguage = "ja";

    // FORK: transcription-only is a target language now, not a toggle.
    // Picking it sets SpeechToTextOnly (see the TargetCombo handler);
    // TargetLanguage itself always stays a real language, so the
    // recognizers never see this code.
    public const string TranscriptionOnlyTarget = "transcription";

    [JsonIgnore]
    public string TargetLanguage
    {
        get => _targetLanguage;
        set
        {
            if (_targetLanguage != value)
            {
                _targetLanguage = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("light_mode")] private bool _lightMode = false;

    [JsonIgnore]
    public bool LightMode
    {
        get => _lightMode;
        set
        {
            if (_lightMode != value)
            {
                _lightMode = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("speech_to_text_only")] private bool _speechToTextOnly = false;

    [JsonIgnore]
    public bool SpeechToTextOnly
    {
        get => _speechToTextOnly;
        set
        {
            if (_speechToTextOnly != value)
            {
                _speechToTextOnly = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("microphone")] private string _microphone = string.Empty;

    [JsonIgnore]
    public string Microphone
    {
        get => _microphone;
        set
        {
            if (_microphone != value)
            {
                _microphone = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("translation_only")] private bool _translationOnly = false;

    [JsonIgnore]
    public bool TranslationOnly
    {
        get => _translationOnly;
        set
        {
            if (_translationOnly != value)
            {
                _translationOnly = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("disable_when_muted")] private bool _disableWhenMuted = false;

    [JsonIgnore]
    public bool DisableWhenMuted
    {
        get => _disableWhenMuted;
        set
        {
            if (_disableWhenMuted != value)
            {
                _disableWhenMuted = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("chatbox_wait_per_char_ms")] private int _chatboxWaitPerCharMs = 30;

    [JsonIgnore]
    public int ChatboxWaitPerCharMs
    {
        get => _chatboxWaitPerCharMs;
        set
        {
            if (_chatboxWaitPerCharMs != value)
            {
                _chatboxWaitPerCharMs = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("osc_port")] private int _oscPort = 9000;

    [JsonIgnore]
    public int OscPort
    {
        get => _oscPort;
        set
        {
            if (_oscPort != value)
            {
                _oscPort = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("send_to_chatbox")] private bool _sendToChatbox = true;

    [JsonIgnore]
    public bool SendToChatbox
    {
        get => _sendToChatbox;
        set
        {
            if (_sendToChatbox != value)
            {
                _sendToChatbox = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("send_user_data")] private bool _sendUserData = false;

    [JsonIgnore]
    public bool SendUserData
    {
        get => _sendUserData;
        set
        {
            if (_sendUserData != value)
            {
                _sendUserData = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("recognizer")] private int _recognizer = 0;

    [JsonIgnore]
    public int Recognizer
    {
        get => _recognizer;
        set
        {
            if (_recognizer != value)
            {
                _recognizer = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("translator")] private int _translator = 0;

    [JsonIgnore]
    public int Translator
    {
        get => _translator;
        set
        {
            if (_translator != value)
            {
                _translator = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("desktop_translation")] private bool _desktopTranslation = true;

    [JsonIgnore]
    public bool DesktopTranslation
    {
        get => _desktopTranslation;
        set
        {
            if (_desktopTranslation != value)
            {
                _desktopTranslation = value;
                OnPropertyChanged();
            }
        }
    }
    
    [JsonProperty("send_without_waiting_for_finish")] private bool _sendWithoutWaitingForFinish = false;

    [JsonIgnore]
    public bool SendWithoutWaitingForFinish
    {
        get => _sendWithoutWaitingForFinish;
        set
        {
            if (_sendWithoutWaitingForFinish != value)
            {
                _sendWithoutWaitingForFinish = value;
                OnPropertyChanged();
            }
        }
    }
    
    [JsonProperty("groq_api_key")] private string _groqApiKey = "";

    [JsonIgnore]
    public string GroqApiKey
    {
        get => _groqApiKey;
        set
        {
            if (_groqApiKey != value)
            {
                _groqApiKey = value;
                OnPropertyChanged();
            }
        }
    }
    
    [JsonProperty("gemini_api_key")] private string _geminiApiKey = "";

    [JsonIgnore]
    public string GeminiApiKey
    {
        get => _geminiApiKey;
        set
        {
            if (_geminiApiKey != value)
            {
                _geminiApiKey = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    // FORK (feed-overlay): overlay/feed settings. Additive only; unknown to
    // upstream builds, which ignore extra JSON members on load.
    [JsonProperty("overlay_max_entries")] private int _overlayMaxEntries = 6;

    [JsonIgnore]
    public int OverlayMaxEntries
    {
        get => _overlayMaxEntries;
        set
        {
            if (_overlayMaxEntries != value)
            {
                _overlayMaxEntries = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_font_size")] private int _overlayFontSize = 64;

    [JsonIgnore]
    public int OverlayFontSize
    {
        get => _overlayFontSize;
        set
        {
            if (_overlayFontSize != value)
            {
                _overlayFontSize = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_opacity")] private int _overlayOpacity = 85;

    [JsonIgnore]
    public int OverlayOpacity
    {
        get => _overlayOpacity;
        set
        {
            if (_overlayOpacity != value)
            {
                _overlayOpacity = value;
                OnPropertyChanged();
            }
        }
    }

    // FORK: one VR overlay per anchor, each independently enabled
    // (0 = HMD, 1 = left hand/controller, 2 = right hand/controller).
    // Replaces the single shared overlay_anchor.
    [JsonProperty("overlay_hmd_enabled")] private bool _overlayHmdEnabled = true;

    [JsonIgnore]
    public bool OverlayHmdEnabled
    {
        get => _overlayHmdEnabled;
        set
        {
            if (_overlayHmdEnabled != value)
            {
                _overlayHmdEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_left_enabled")] private bool _overlayLeftEnabled = false;

    [JsonIgnore]
    public bool OverlayLeftEnabled
    {
        get => _overlayLeftEnabled;
        set
        {
            if (_overlayLeftEnabled != value)
            {
                _overlayLeftEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_right_enabled")] private bool _overlayRightEnabled = false;

    [JsonIgnore]
    public bool OverlayRightEnabled
    {
        get => _overlayRightEnabled;
        set
        {
            if (_overlayRightEnabled != value)
            {
                _overlayRightEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_width_cm")] private int _overlayWidthCm = 90;

    [JsonIgnore]
    public int OverlayWidthCm
    {
        get => _overlayWidthCm;
        set
        {
            if (_overlayWidthCm != value)
            {
                _overlayWidthCm = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("desktop_overlay_enabled")] private bool _desktopOverlayEnabled = true;

    [JsonIgnore]
    public bool DesktopOverlayEnabled
    {
        get => _desktopOverlayEnabled;
        set
        {
            if (_desktopOverlayEnabled != value)
            {
                _desktopOverlayEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    // Seconds the overlay stays visible after the last update; 0 = always show.
    [JsonProperty("overlay_display_duration_sec")] private int _overlayDisplayDurationSec = 0;

    [JsonIgnore]
    public int OverlayDisplayDurationSec
    {
        get => _overlayDisplayDurationSec;
        set
        {
            if (_overlayDisplayDurationSec != value)
            {
                _overlayDisplayDurationSec = value;
                OnPropertyChanged();
            }
        }
    }

    // VR overlay fade-out length in seconds once the display duration elapses.
    [JsonProperty("overlay_fadeout_duration_sec")] private int _overlayFadeoutDurationSec = 2;

    [JsonIgnore]
    public int OverlayFadeoutDurationSec
    {
        get => _overlayFadeoutDurationSec;
        set
        {
            if (_overlayFadeoutDurationSec != value)
            {
                _overlayFadeoutDurationSec = value;
                OnPropertyChanged();
            }
        }
    }

    // Position offset in meters, applied on top of the anchor preset —
    // one per anchor now (was a single shared overlay_pos_x).
    [JsonProperty("overlay_pos_x_hmd")] private double _overlayPosXHmd = 0;

    [JsonIgnore]
    public double OverlayPosXHmd
    {
        get => _overlayPosXHmd;
        set
        {
            if (_overlayPosXHmd != value)
            {
                _overlayPosXHmd = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_x_left")] private double _overlayPosXLeft = 0;

    [JsonIgnore]
    public double OverlayPosXLeft
    {
        get => _overlayPosXLeft;
        set
        {
            if (_overlayPosXLeft != value)
            {
                _overlayPosXLeft = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_x_right")] private double _overlayPosXRight = 0;

    [JsonIgnore]
    public double OverlayPosXRight
    {
        get => _overlayPosXRight;
        set
        {
            if (_overlayPosXRight != value)
            {
                _overlayPosXRight = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_y_hmd")] private double _overlayPosYHmd = 0;

    [JsonIgnore]
    public double OverlayPosYHmd
    {
        get => _overlayPosYHmd;
        set
        {
            if (_overlayPosYHmd != value)
            {
                _overlayPosYHmd = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_y_left")] private double _overlayPosYLeft = 0;

    [JsonIgnore]
    public double OverlayPosYLeft
    {
        get => _overlayPosYLeft;
        set
        {
            if (_overlayPosYLeft != value)
            {
                _overlayPosYLeft = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_y_right")] private double _overlayPosYRight = 0;

    [JsonIgnore]
    public double OverlayPosYRight
    {
        get => _overlayPosYRight;
        set
        {
            if (_overlayPosYRight != value)
            {
                _overlayPosYRight = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_z_hmd")] private double _overlayPosZHmd = 0;

    [JsonIgnore]
    public double OverlayPosZHmd
    {
        get => _overlayPosZHmd;
        set
        {
            if (_overlayPosZHmd != value)
            {
                _overlayPosZHmd = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_z_left")] private double _overlayPosZLeft = 0;

    [JsonIgnore]
    public double OverlayPosZLeft
    {
        get => _overlayPosZLeft;
        set
        {
            if (_overlayPosZLeft != value)
            {
                _overlayPosZLeft = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_pos_z_right")] private double _overlayPosZRight = 0;

    [JsonIgnore]
    public double OverlayPosZRight
    {
        get => _overlayPosZRight;
        set
        {
            if (_overlayPosZRight != value)
            {
                _overlayPosZRight = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonProperty("overlay_show_original")] private bool _overlayShowOriginal = true;

    [JsonIgnore]
    public bool OverlayShowOriginal
    {
        get => _overlayShowOriginal;
        set
        {
            if (_overlayShowOriginal != value)
            {
                _overlayShowOriginal = value;
                OnPropertyChanged();
            }
        }
    }

    // FORK: show the original transcription alongside the translation in the
    // app log. Default true.
    [JsonProperty("feed_show_transcription")] private bool _feedShowTranscription = true;

    [JsonIgnore]
    public bool FeedShowTranscription
    {
        get => _feedShowTranscription;
        set
        {
            if (_feedShowTranscription != value)
            {
                _feedShowTranscription = value;
                OnPropertyChanged();
            }
        }
    }
    // FORK: run the microphone pipeline at all ("Translate my speech").
    // Default true. When false, Start() skips the mic pipeline entirely so
    // only incoming (desktop) speech is transcribed/translated.
    [JsonProperty("mic_translation")] private bool _micTranslation = true;

    [JsonIgnore]
    public bool MicTranslation
    {
        get => _micTranslation;
        set
        {
            if (_micTranslation != value)
            {
                _micTranslation = value;
                OnPropertyChanged();
            }
        }
    }
    // FORK: log text size in the app window. Default 10.
    [JsonProperty("log_font_size")] private int _logFontSize = 10;

    [JsonIgnore]
    public int LogFontSize
    {
        get => _logFontSize;
        set
        {
            if (_logFontSize != value)
            {
                _logFontSize = value;
                OnPropertyChanged();
            }
        }
    }
    // FORK: how many entries the app log keeps (engine feed + log view).
    // Default 200, the previous engine cap.
    [JsonProperty("log_max_entries")] private int _logMaxEntries = 200;

    [JsonIgnore]
    public int LogMaxEntries
    {
        get => _logMaxEntries;
        set
        {
            if (_logMaxEntries != value)
            {
                _logMaxEntries = value;
                OnPropertyChanged();
            }
        }
    }
    // FORK: Uno UI scale percent for touch/VR use. 100 = current size.
    // Applied live by MainPage; no restart needed.
    [JsonProperty("ui_scale")] private int _uiScale = 100;

    [JsonIgnore]
    public int UiScale
    {
        get => _uiScale;
        set
        {
            var clamped = Math.Clamp(value, 80, 250);
            if (_uiScale != clamped)
            {
                _uiScale = clamped;
                OnPropertyChanged();
            }
        }
    }
    // FORK: Uno UI language code (en/ko/ja/zh/ar/es). "" means never
    // chosen — MainPage follows the Windows display language instead.
    [JsonProperty("ui_language")] private string _uiLanguage = "";

    [JsonIgnore]
    public string UiLanguage
    {
        get => _uiLanguage;
        set
        {
            if (_uiLanguage != value)
            {
                _uiLanguage = value;
                OnPropertyChanged();
            }
        }
    }
    // END FORK

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public delegate void OnConfigUpdate();

public static class AppConfig
{
    public static ConfigObject ConfigObject;
    public static event OnConfigUpdate? OnUpdate;
    private static string _currentConfigPath;

    // FORK: when true, app data (config.json, logs) lives next to the executable
    // instead of %APPDATA%. The Uno host sets this; upstream hosts keep default.
    public static bool UseExecutableDirectory { get; set; }

    public static string GetLegacyAppFolder()
    {
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(basePath, "Kikitan Translator");
    }

    public static string GetAppFolder()
    {
        if (UseExecutableDirectory)
            return AppContext.BaseDirectory;

        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string appFolder = Path.Combine(basePath, "Kikitan Translator");
        Directory.CreateDirectory(appFolder);

        return appFolder;
    }

    public static void Load()
    {
        // FORK: first run next to the exe — migrate config from the legacy location.
        if (UseExecutableDirectory)
        {
            var newPath = Path.Join(GetAppFolder(), "config.json");
            var legacyPath = Path.Join(GetLegacyAppFolder(), "config.json");
            if (!File.Exists(newPath) && File.Exists(legacyPath))
            {
                try
                {
                    File.Copy(legacyPath, newPath);
                    Log.Information("[FORK] Migrated config from {Legacy}", legacyPath);
                }
                catch (Exception e)
                {
                    Log.Warning(e, "[FORK] Config migration failed");
                }
            }
        }

        Load(Path.Join(GetAppFolder(), "config.json"));
    }

    public static void Load(string configPath)
    {
        if (!Path.Exists(configPath))
        {
            Log.Warning("[CFG]  Specified path is nonexistent (perhaps first launch?). Using the default configuration");

            ConfigObject = new ConfigObject();
            ConfigObject.PropertyChanged += OnConfigPropertyChanged;
            _currentConfigPath = configPath;
            
            SaveConfig();

            return;
        }

        try
        {
            var text = File.ReadAllText(configPath);
            ConfigObject? cfg = JsonConvert.DeserializeObject<ConfigObject>(text);
            if (cfg == null)
            {
                Log.Error("[CFG]  Deserialization result returned null!");

                return;
            }

            ConfigObject = cfg;
            // FORK: migrate the single shared anchor/position to per-anchor
            // settings (runs before PropertyChanged is attached, so it
            // does not trigger a save; the next save persists it).
            MigrateOverlayAnchors(cfg, text);
            ConfigObject.PropertyChanged += OnConfigPropertyChanged;
            _currentConfigPath = configPath;
            
            Log.Information($"[CFG]  Loaded from {configPath}");
        }
        catch (Exception e)
        {
            Log.Error($"[CFG]  Error occured while trying to load the config file!: {e}");

            return;
        }
    }

    // FORK: one-time migration from the single shared anchor/position
    // (overlay_anchor, overlay_pos_x/y/z) to per-anchor settings. Only
    // runs when the file has the old keys but not the new ones: the old
    // anchor becomes the one enabled anchor, and the old position is
    // copied to all three anchors so nothing moves.
    private static void MigrateOverlayAnchors(ConfigObject cfg, string text)
    {
        try
        {
            var raw = JObject.Parse(text);
            if (raw["overlay_hmd_enabled"] != null || raw["overlay_anchor"] == null) return;

            var anchor = Math.Clamp((int?)raw["overlay_anchor"] ?? 0, 0, 2);
            var px = (double?)raw["overlay_pos_x"] ?? 0;
            var py = (double?)raw["overlay_pos_y"] ?? 0;
            var pz = (double?)raw["overlay_pos_z"] ?? 0;

            cfg.OverlayHmdEnabled = anchor == 0;
            cfg.OverlayLeftEnabled = anchor == 1;
            cfg.OverlayRightEnabled = anchor == 2;
            cfg.OverlayPosXHmd = cfg.OverlayPosXLeft = cfg.OverlayPosXRight = px;
            cfg.OverlayPosYHmd = cfg.OverlayPosYLeft = cfg.OverlayPosYRight = py;
            cfg.OverlayPosZHmd = cfg.OverlayPosZLeft = cfg.OverlayPosZRight = pz;

            Log.Information("[FORK] Migrated overlay anchor {Anchor} to per-anchor settings", anchor);
        }
        catch (Exception e)
        {
            Log.Warning(e, "[FORK] Overlay anchor migration failed; keeping defaults");
        }
    }
    
    public static void SaveConfig() {
        File.WriteAllText(_currentConfigPath, JsonConvert.SerializeObject(ConfigObject, Formatting.Indented));
        
        Log.Verbose($"[CFG]  Saved to {_currentConfigPath}");
    }

    private static void OnConfigPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        SaveConfig();
        
        OnUpdate?.Invoke();   
    }
}