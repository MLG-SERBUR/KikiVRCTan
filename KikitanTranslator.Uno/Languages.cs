// FORK (feed-overlay): language tables generated from
// KikitanTranslator.Photino/UserInterface/src/util/constants.ts (upstream).
// Regenerate if upstream adds languages.

using KikitanTranslator.Utility;

namespace KikitanTranslator.Uno;

public static class Languages
{
    public static readonly (string Code, string Name)[] Source =
    [
        ("en", "English"),
        ("ja", "Japanese"),
        ("ar", "Arabic"),
        ("zh", "Chinese"),
        ("cs", "Czech"),
        ("nl", "Dutch"),
        ("fi", "Finnish"),
        ("fr", "French"),
        ("de", "German"),
        ("hu", "Hungarian"),
        ("id", "Indonesian"),
        ("it", "Italian"),
        ("ko", "Korean"),
        ("no", "Norwegian"),
        ("pl", "Polish"),
        ("pt", "Portuguese"),
        ("ro", "Romanian"),
        ("ru", "Russian"),
        ("es-AR", "Spanish (Argentina)"),
        ("es-CL", "Spanish (Chile)"),
        ("es-MX", "Spanish (Mexico)"),
        ("es-PE", "Spanish (Peru)"),
        ("es-ES", "Spanish (Spain)"),
        ("es-US", "Spanish (US)"),
        ("sv", "Swedish"),
        ("tr", "Turkish"),
    ];

    public static readonly (string Code, string Name)[] Target =
    [
        // FORK: transcription-only is a target, not a toggle — first in
        // the list. Picking it sets SpeechToTextOnly (MainPage); the code
        // itself is never a recognizer or translator language.
        (ConfigObject.TranscriptionOnlyTarget, "Transcription only"),
        ("en", "English"),
        ("ja", "Japanese"),
        ("ar", "Arabic"),
        ("hy", "Armenian"),
        ("bn", "Bengali"),
        ("bg", "Bulgarian"),
        ("ca", "Catalan"),
        ("zh", "Chinese"),
        ("hr", "Croatian"),
        ("cs", "Czech"),
        ("da", "Danish"),
        ("nl", "Dutch"),
        ("et", "Estonian"),
        ("fi", "Finnish"),
        ("fr", "French"),
        ("de", "German"),
        ("el", "Greek"),
        ("gu", "Gujarati"),
        ("hi", "Hindi"),
        ("hu", "Hungarian"),
        ("is", "Icelandic"),
        ("id", "Indonesian"),
        ("it", "Italian"),
        ("kk", "Kazakh"),
        ("km", "Khmer"),
        ("ko", "Korean"),
        ("lo", "Lao"),
        ("lv", "Latvian"),
        ("lt", "Lithuanian"),
        ("mk", "Macedonian"),
        ("mr", "Marathi"),
        ("mn", "Mongolian"),
        ("ne", "Nepali"),
        ("no", "Norwegian"),
        ("no", "Norwegian"),
        ("or", "Odia"),
        ("pa", "Punjabi"),
        ("fa", "Persian"),
        ("pl", "Polish"),
        ("pt", "Portuguese"),
        ("ro", "Romanian"),
        ("ru", "Russian"),
        ("si", "Sinhala"),
        ("sk", "Slovak"),
        ("sl", "Slovenian"),
        ("es", "Spanish"),
        ("sv", "Swedish"),
        ("ta", "Tamil"),
        ("te", "Telugu"),
        ("th", "Thai"),
        ("tr", "Turkish"),
        ("uk", "Ukrainian"),
        ("ur", "Urdu"),
        ("uz", "Uzbek"),
        ("vi", "Vietnamese"),
    ];

}