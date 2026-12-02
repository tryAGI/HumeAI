
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to a `noul` question.
    /// </summary>
    public sealed partial class AnswerVariant1
    {
        /// <summary>
        /// The primitive of the question answered. Always `noul`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant1TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.AnswerVariant1Type Type { get; set; }

        /// <summary>
        /// The estimated share of human raters who would answer yes, from 0 to 1. A value near 0.5 means raters would split, not that the model is unsure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noul")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Noul { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant1" /> class.
        /// </summary>
        /// <param name="noul">
        /// The estimated share of human raters who would answer yes, from 0 to 1. A value near 0.5 means raters would split, not that the model is unsure.
        /// </param>
        /// <param name="type">
        /// The primitive of the question answered. Always `noul`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnswerVariant1(
            double noul,
            global::HumeAI.AudioDecisions.AnswerVariant1Type type)
        {
            this.Type = type;
            this.Noul = noul;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnswerVariant1" /> class.
        /// </summary>
        public AnswerVariant1()
        {
        }

    }
}