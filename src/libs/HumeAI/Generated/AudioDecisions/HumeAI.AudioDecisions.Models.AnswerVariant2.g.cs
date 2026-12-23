
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to a `choice` question.
    /// </summary>
    public sealed partial class AnswerVariant2
    {
        /// <summary>
        /// The primitive of the question answered. Always `choice`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant2TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.AnswerVariant2Type Type { get; set; }

        /// <summary>
        /// The name of the option with the highest probability.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Choice { get; set; }

        /// <summary>
        /// How much human raters would agree, from 0 when every option is equally likely to 1 when all probability is on one option.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        /// The probability of each option, keyed by option name. Each estimates the share of human raters who would choose the option, and together they sum to 1, within rounding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double> Probabilities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant2" /> class.
        /// </summary>
        /// <param name="choice">
        /// The name of the option with the highest probability.
        /// </param>
        /// <param name="confidence">
        /// How much human raters would agree, from 0 when every option is equally likely to 1 when all probability is on one option.
        /// </param>
        /// <param name="probabilities">
        /// The probability of each option, keyed by option name. Each estimates the share of human raters who would choose the option, and together they sum to 1, within rounding.
        /// </param>
        /// <param name="type">
        /// The primitive of the question answered. Always `choice`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnswerVariant2(
            string choice,
            double confidence,
            global::System.Collections.Generic.Dictionary<string, double> probabilities,
            global::HumeAI.AudioDecisions.AnswerVariant2Type type)
        {
            this.Type = type;
            this.Choice = choice ?? throw new global::System.ArgumentNullException(nameof(choice));
            this.Confidence = confidence;
            this.Probabilities = probabilities ?? throw new global::System.ArgumentNullException(nameof(probabilities));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant2" /> class.
        /// </summary>
        public AnswerVariant2()
        {
        }

    }
}