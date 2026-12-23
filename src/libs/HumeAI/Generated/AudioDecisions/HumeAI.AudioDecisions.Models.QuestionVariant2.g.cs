
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// Asks which of two or more unordered options applies. The question can hold up to 2,000 characters in total, counting `instructions` and every option's `name` and `description`. A question over the total is rejected with `question_invalid`.
    /// </summary>
    public sealed partial class QuestionVariant2
    {
        /// <summary>
        /// The question's primitive. Always `choice`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant2TypeJsonConverter))]
        public global::HumeAI.AudioDecisions.QuestionVariant2Type Type { get; set; }

        /// <summary>
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// The options, presented to the model in the order listed. A question with fewer than two options or more than 20, or with duplicate names, is rejected with `question_invalid`. Options that are files come before options that are text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Criterion> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant2" /> class.
        /// </summary>
        /// <param name="instructions">
        /// The question, written in natural language. In a request with several files, it can mark one file, such as `{{take_a}}`, which plays at that point in the text.
        /// </param>
        /// <param name="criteria">
        /// The options, presented to the model in the order listed. A question with fewer than two options or more than 20, or with duplicate names, is rejected with `question_invalid`. Options that are files come before options that are text.
        /// </param>
        /// <param name="type">
        /// The question's primitive. Always `choice`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuestionVariant2(
            string instructions,
            global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Criterion> criteria,
            global::HumeAI.AudioDecisions.QuestionVariant2Type type)
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionVariant2" /> class.
        /// </summary>
        public QuestionVariant2()
        {
        }

    }
}