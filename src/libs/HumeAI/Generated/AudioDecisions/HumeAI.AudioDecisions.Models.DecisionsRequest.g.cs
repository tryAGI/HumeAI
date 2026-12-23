
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The `request` part: the questions to answer and optional context.
    /// </summary>
    public sealed partial class DecisionsRequest
    {
        /// <summary>
        /// Background information the model considers alongside the audio, such as the setting or who is speaking. It cannot mark a file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public string? Context { get; set; }

        /// <summary>
        /// The questions to answer: at most 20 `noul`, `choice` and `score` questions together, and at most 5 `span` questions. Each key is a question ID you choose, such as `agent_tone`, and can be any non-empty string of up to 256 characters. The response returns each answer under the same ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question> Questions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsRequest" /> class.
        /// </summary>
        /// <param name="questions">
        /// The questions to answer: at most 20 `noul`, `choice` and `score` questions together, and at most 5 `span` questions. Each key is a question ID you choose, such as `agent_tone`, and can be any non-empty string of up to 256 characters. The response returns each answer under the same ID.
        /// </param>
        /// <param name="context">
        /// Background information the model considers alongside the audio, such as the setting or who is speaking. It cannot mark a file.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsRequest(
            global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question> questions,
            string? context)
        {
            this.Context = context;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsRequest" /> class.
        /// </summary>
        public DecisionsRequest()
        {
        }

    }
}