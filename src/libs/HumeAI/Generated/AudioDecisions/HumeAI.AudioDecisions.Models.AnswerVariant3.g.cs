
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to a `score` question.
    /// </summary>
    public sealed partial class AnswerVariant3
    {
        /// <summary>
        /// The primitive of the question answered. Always `score`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant3TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.AnswerVariant3Type Type { get; set; }

        /// <summary>
        /// The probability-weighted mean of the level indices, from 0 to the index of the highest level.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Score { get; set; }

        /// <summary>
        /// How much human raters would agree, from 0 when the probabilities are at least as spread out as a uniform distribution to 1 when all probability is on one level.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        /// The probability of each level, keyed by level index as a string. Each estimates the share of human raters who would choose the level, and together they sum to 1, within rounding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double> Probabilities { get; set; }

        /// <summary>
        /// The text of each level, as given in the question's `criteria`, keyed by level index like `probabilities`, so a score can be read without relying on the key order of a JSON object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("legend")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Legend { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant3" /> class.
        /// </summary>
        /// <param name="score">
        /// The probability-weighted mean of the level indices, from 0 to the index of the highest level.
        /// </param>
        /// <param name="confidence">
        /// How much human raters would agree, from 0 when the probabilities are at least as spread out as a uniform distribution to 1 when all probability is on one level.
        /// </param>
        /// <param name="probabilities">
        /// The probability of each level, keyed by level index as a string. Each estimates the share of human raters who would choose the level, and together they sum to 1, within rounding.
        /// </param>
        /// <param name="legend">
        /// The text of each level, as given in the question's `criteria`, keyed by level index like `probabilities`, so a score can be read without relying on the key order of a JSON object.
        /// </param>
        /// <param name="type">
        /// The primitive of the question answered. Always `score`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnswerVariant3(
            double score,
            double confidence,
            global::System.Collections.Generic.Dictionary<string, double> probabilities,
            global::System.Collections.Generic.Dictionary<string, string> legend,
            global::HumeAI.AudioDecisions.AnswerVariant3Type type)
        {
            this.Type = type;
            this.Score = score;
            this.Confidence = confidence;
            this.Probabilities = probabilities ?? throw new global::System.ArgumentNullException(nameof(probabilities));
            this.Legend = legend ?? throw new global::System.ArgumentNullException(nameof(legend));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant3" /> class.
        /// </summary>
        public AnswerVariant3()
        {
        }

    }
}