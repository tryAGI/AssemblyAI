
#nullable enable

namespace AssemblyAI
{
    /// <summary>
    /// Specify options for [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection).
    /// </summary>
    public sealed partial class TranscriptOptionalParamsLanguageDetectionOptions
    {
        /// <summary>
        /// List of languages expected in the audio file. Defaults to all supported languages except `cy`, `mi`, `tl`, `ms`, `nn`, `si`, `jw`, `yo`, and `sr`. Set to `["all"]` to include them. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_languages")]
        public global::System.Collections.Generic.IList<string>? ExpectedLanguages { get; set; }

        /// <summary>
        /// If the detected language of the audio file is not in the list of expected languages, the `fallback_language` is used. Specify `"auto"` to let our model choose the fallback language from `expected_languages` with the highest confidence score. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_language")]
        public string? FallbackLanguage { get; set; }

        /// <summary>
        /// Whether [code switching](https://www.assemblyai.com/docs/pre-recorded-audio/code-switching) should be detected. Only supported on Universal-2. AssemblyAI-STT-3.7 code-switches natively, so this option doesn't apply to it.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_switching")]
        public bool? CodeSwitching { get; set; }

        /// <summary>
        /// The confidence threshold for [code switching](https://www.assemblyai.com/docs/pre-recorded-audio/code-switching) detection. If the code switching confidence is below this threshold, the transcript will be processed in the language with the highest `language_detection_confidence` score.<br/>
        /// Default Value: 0.3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_switching_confidence_threshold")]
        public double? CodeSwitchingConfidenceThreshold { get; set; }

        /// <summary>
        /// Render the transcript in a regional variant of the detected language. Supported values are `en_au` (Australian English) and `en_uk` (British English) — only English is supported today, and you can specify at most one locale per base language. Base or default-region codes such as `en` and `en_us` are not localization variants and return a `400`.<br/>
        /// When the detected language matches the requested locale's base language, the transcript uses that locale's spelling and `language_code` returns the region-aware code (for example `en_au`) instead of the base `en`. Otherwise, when the detected language isn't available as a locale, the option is ignored. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("localization")]
        public global::System.Collections.Generic.IList<string>? Localization { get; set; }

        /// <summary>
        /// Controls what happens when no speech is detected in the audio. With `error` (the default), the transcript fails and the reason is returned in `error`. With `fallback`, the transcript completes with an empty `text`, `language_code` is set to the `fallback_language`, and an explanatory warning is returned in `metadata.warnings`.<br/>
        /// `fallback` requires `fallback_language` to be set to a specific language code; `auto` returns a `400`. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.<br/>
        /// Default Value: error
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("on_no_speech_detected")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::AssemblyAI.JsonConverters.TranscriptOptionalParamsLanguageDetectionOptionsOnNoSpeechDetectedJsonConverter))]
        public global::AssemblyAI.TranscriptOptionalParamsLanguageDetectionOptionsOnNoSpeechDetected? OnNoSpeechDetected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptOptionalParamsLanguageDetectionOptions" /> class.
        /// </summary>
        /// <param name="expectedLanguages">
        /// List of languages expected in the audio file. Defaults to all supported languages except `cy`, `mi`, `tl`, `ms`, `nn`, `si`, `jw`, `yo`, and `sr`. Set to `["all"]` to include them. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.
        /// </param>
        /// <param name="fallbackLanguage">
        /// If the detected language of the audio file is not in the list of expected languages, the `fallback_language` is used. Specify `"auto"` to let our model choose the fallback language from `expected_languages` with the highest confidence score. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="codeSwitching">
        /// Whether [code switching](https://www.assemblyai.com/docs/pre-recorded-audio/code-switching) should be detected. Only supported on Universal-2. AssemblyAI-STT-3.7 code-switches natively, so this option doesn't apply to it.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="codeSwitchingConfidenceThreshold">
        /// The confidence threshold for [code switching](https://www.assemblyai.com/docs/pre-recorded-audio/code-switching) detection. If the code switching confidence is below this threshold, the transcript will be processed in the language with the highest `language_detection_confidence` score.<br/>
        /// Default Value: 0.3
        /// </param>
        /// <param name="localization">
        /// Render the transcript in a regional variant of the detected language. Supported values are `en_au` (Australian English) and `en_uk` (British English) — only English is supported today, and you can specify at most one locale per base language. Base or default-region codes such as `en` and `en_us` are not localization variants and return a `400`.<br/>
        /// When the detected language matches the requested locale's base language, the transcript uses that locale's spelling and `language_code` returns the region-aware code (for example `en_au`) instead of the base `en`. Otherwise, when the detected language isn't available as a locale, the option is ignored. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.
        /// </param>
        /// <param name="onNoSpeechDetected">
        /// Controls what happens when no speech is detected in the audio. With `error` (the default), the transcript fails and the reason is returned in `error`. With `fallback`, the transcript completes with an empty `text`, `language_code` is set to the `fallback_language`, and an explanatory warning is returned in `metadata.warnings`.<br/>
        /// `fallback` requires `fallback_language` to be set to a specific language code; `auto` returns a `400`. See [Automatic Language Detection](https://www.assemblyai.com/docs/pre-recorded-audio/language-detection) for more details.<br/>
        /// Default Value: error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptOptionalParamsLanguageDetectionOptions(
            global::System.Collections.Generic.IList<string>? expectedLanguages,
            string? fallbackLanguage,
            bool? codeSwitching,
            double? codeSwitchingConfidenceThreshold,
            global::System.Collections.Generic.IList<string>? localization,
            global::AssemblyAI.TranscriptOptionalParamsLanguageDetectionOptionsOnNoSpeechDetected? onNoSpeechDetected)
        {
            this.ExpectedLanguages = expectedLanguages;
            this.FallbackLanguage = fallbackLanguage;
            this.CodeSwitching = codeSwitching;
            this.CodeSwitchingConfidenceThreshold = codeSwitchingConfidenceThreshold;
            this.Localization = localization;
            this.OnNoSpeechDetected = onNoSpeechDetected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptOptionalParamsLanguageDetectionOptions" /> class.
        /// </summary>
        public TranscriptOptionalParamsLanguageDetectionOptions()
        {
        }

    }
}