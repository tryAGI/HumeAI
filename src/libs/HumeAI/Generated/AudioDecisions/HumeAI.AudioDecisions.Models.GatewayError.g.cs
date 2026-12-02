
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The body of an error that Hume's API gateway answers before the request reaches the service: a `401` for a missing or invalid credential, a `429` for a rate limit, and a `404` for a path or HTTP method the API does not serve. It carries neither `type` nor `code`.
    /// </summary>
    public sealed partial class GatewayError
    {
        /// <summary>
        /// A description of the problem for a person.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// The ID of the request. A `401` carries it only when an API key was rejected, and a `429` never does.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayError" /> class.
        /// </summary>
        /// <param name="message">
        /// A description of the problem for a person.
        /// </param>
        /// <param name="requestId">
        /// The ID of the request. A `401` carries it only when an API key was rejected, and a `429` never does.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GatewayError(
            string message,
            string? requestId)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayError" /> class.
        /// </summary>
        public GatewayError()
        {
        }

    }
}