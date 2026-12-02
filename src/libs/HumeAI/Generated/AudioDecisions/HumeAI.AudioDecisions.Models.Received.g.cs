
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// What the model received for a decisions request, which is what the request is billed.
    /// </summary>
    public sealed partial class Received
    {
        /// <summary>
        /// The input tokens this request is billed. `POST /v0/decisions/file/input_tokens` estimates them before a request is sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Received" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// The input tokens this request is billed. `POST /v0/decisions/file/input_tokens` estimates them before a request is sent.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Received(
            int inputTokens)
        {
            this.InputTokens = inputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Received" /> class.
        /// </summary>
        public Received()
        {
        }

    }
}