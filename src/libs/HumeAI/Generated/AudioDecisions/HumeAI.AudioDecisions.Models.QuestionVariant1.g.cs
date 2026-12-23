
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// Asks a yes or no question. Optionally, say what counts as yes or no in `criteria`.
    /// </summary>
    public sealed partial class QuestionVariant1
    {
        /// <summary>
        /// The question's primitive. Always `noul`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant1TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.QuestionVariant1Type Type { get; set; }

        /// <summary>
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// Guidance on what counts as a yes or a no answer. The model reads it along with the question.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::HumeAI.AudioDecisions.NoulCriteria? Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant1" /> class.
        /// </summary>
        /// <param name="instructions">
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </param>
        /// <param name="type">
        /// The question's primitive. Always `noul`.
        /// </param>
        /// <param name="criteria">
        /// Guidance on what counts as a yes or a no answer. The model reads it along with the question.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuestionVariant1(
            string instructions,
            global::HumeAI.AudioDecisions.QuestionVariant1Type type,
            global::HumeAI.AudioDecisions.NoulCriteria? criteria)
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant1" /> class.
        /// </summary>
        public QuestionVariant1()
        {
        }

    }
}