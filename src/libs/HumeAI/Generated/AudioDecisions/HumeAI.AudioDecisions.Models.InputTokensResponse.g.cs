
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The estimated number of input tokens for a decisions request.
    /// </summary>
    public sealed partial class InputTokensResponse
    {
        /// <summary>
        /// The estimated number of input tokens for the request: what `POST /v0/decisions/file` would bill it, as its response's `received.input_tokens`. The estimate counts audio from its duration rather than the file itself, so it can differ slightly.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("estimated_input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EstimatedInputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputTokensResponse" /> class.
        /// </summary>
        /// <param name="estimatedInputTokens">
        /// The estimated number of input tokens for the request: what `POST /v0/decisions/file` would bill it, as its response's `received.input_tokens`. The estimate counts audio from its duration rather than the file itself, so it can differ slightly.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputTokensResponse(
            int estimatedInputTokens)
        {
            this.EstimatedInputTokens = estimatedInputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputTokensResponse" /> class.
        /// </summary>
        public InputTokensResponse()
        {
        }

    }
}