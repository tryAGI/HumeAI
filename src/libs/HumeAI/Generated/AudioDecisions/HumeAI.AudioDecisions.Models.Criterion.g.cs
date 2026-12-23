
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// One option of a `choice` question. The model reads the option's `name` and, when it has one, its `description`. Answers are keyed by `name`.
    /// </summary>
    public sealed partial class Criterion
    {
        /// <summary>
        /// The option, unique within the question. The model reads it and answers are keyed by it, so make it short and self-explanatory.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// More detail on when the option applies, which the model reads along with the name. The description counts toward the 2,000 characters a question can hold in total. In a request with several files, a description that is only a marker, such as `{{take_a}}`, makes the option that file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Criterion" /> class.
        /// </summary>
        /// <param name="name">
        /// The option, unique within the question. The model reads it and answers are keyed by it, so make it short and self-explanatory.
        /// </param>
        /// <param name="description">
        /// More detail on when the option applies, which the model reads along with the name. The description counts toward the 2,000 characters a question can hold in total. In a request with several files, a description that is only a marker, such as `{{take_a}}`, makes the option that file.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Criterion(
            string name,
            string? description)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Criterion" /> class.
        /// </summary>
        public Criterion()
        {
        }

    }
}