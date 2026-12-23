
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The body of every error response the service answers. The HTTP status says how the request failed and `code` says why.
    /// </summary>
    public sealed partial class ErrorBody
    {
        /// <summary>
        /// The type of the object. Always `error`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorBodyTypeJsonConverter))]
        public global::HumeAI.AudioDecisions.ErrorBodyType Type { get; set; }

        /// <summary>
        /// What went wrong, grouped by the HTTP status it is returned with.<br/>
        /// **`400 Bad Request`**: something in the request needs correcting.<br/>
        /// - `message_invalid`: the request body is malformed or does not match the schema outside a question, for example because a decisions request has no `request` part, no audio file or more than one part named `file`, or an input tokens request has neither `audio_duration_ms` nor `files`. In a request with several files, also when a part name is not valid, no question marks one of the files, or the files or groups of questions are over the limit.<br/>
        /// - `question_invalid`: a question is invalid, including when it does not match the schema, for example because it has duplicate option names or fewer than two options. In a request with several files, also when it marks no file or one that was not uploaded.<br/>
        /// - `audio_decode_failed`: the audio file could not be decoded.<br/>
        /// - `audio_format_unsupported`: send MP3, WAV, or raw mono PCM declared with `audio/pcm`. A named file must be MP3 or WAV.<br/>
        /// - `audio_too_short`: an audio file is shorter than 1 second, or `audio_duration_ms` is under 1000.<br/>
        /// - `audio_too_long`: an audio file is longer than 5 minutes, `audio_duration_ms` is over 300000, or the files one question plays are longer than 10 minutes in total.<br/>
        /// - `marker_limit_exceeded`: a text marks more than one file. Requests with several files only.<br/>
        /// - `audio_position_unsupported`: a file is marked where it cannot play, an option that is text comes before one that is a file, or a question plays more than 5 files. Requests with several files only.<br/>
        /// - `max_tokens_exceeded`: a question's audio and text are too long together. Shorten its files, its text or the `context`. Requests with several files only.<br/>
        /// - `invalid_request`: a query parameter has a value the endpoint does not accept, or `cursor` is not one the endpoint issued. List runs only.<br/>
        /// **`402 Payment Required`**<br/>
        /// - `payment_required`: the organization has no payment method on file, or has an unpaid invoice.<br/>
        /// **`403 Forbidden`**<br/>
        /// - `forbidden`: the credential does not grant access to this API, or the organization is not permitted to use it.<br/>
        /// **`404 Not Found`**<br/>
        /// - `not_found`: no run with this ID exists in your organization.<br/>
        /// **`413 Content Too Large`**<br/>
        /// - `payload_too_large`: the request body is larger than 25,000,000 bytes: for a decisions request, its `request` part and every audio file together.<br/>
        /// **`415 Unsupported Media Type`**<br/>
        /// - `unsupported_media_type`: the request body is not `multipart/form-data` for a decisions request, or not `application/json` for an input tokens request.<br/>
        /// **`500 Internal Server Error`**<br/>
        /// - `internal_error`: an unexpected error occurred on the server. Retry the request; if it keeps failing, contact support, quoting the `request_id`.<br/>
        /// **`503 Service Unavailable`**<br/>
        /// - `server_busy`: the service is at capacity. Retry after the number of seconds in the `Retry-After` header.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HumeAI.AudioDecisions.ErrorCode Code { get; set; }

        /// <summary>
        /// A description of the problem for a person. Its wording may change, so switch on `code`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Where the error was found: a JSON Pointer into the `request` part or the input tokens body, or the name of a part or header. For a field that is missing, unknown or of the wrong type, it can name an enclosing object, such as the question, instead of the field. Omitted when the error has no narrower location than the whole request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("param")]
        public string? Param { get; set; }

        /// <summary>
        /// The ID of the request that failed. Quote it when contacting support.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorBody" /> class.
        /// </summary>
        /// <param name="code">
        /// What went wrong, grouped by the HTTP status it is returned with.<br/>
        /// **`400 Bad Request`**: something in the request needs correcting.<br/>
        /// - `message_invalid`: the request body is malformed or does not match the schema outside a question, for example because a decisions request has no `request` part, no audio file or more than one part named `file`, or an input tokens request has neither `audio_duration_ms` nor `files`. In a request with several files, also when a part name is not valid, no question marks one of the files, or the files or groups of questions are over the limit.<br/>
        /// - `question_invalid`: a question is invalid, including when it does not match the schema, for example because it has duplicate option names or fewer than two options. In a request with several files, also when it marks no file or one that was not uploaded.<br/>
        /// - `audio_decode_failed`: the audio file could not be decoded.<br/>
        /// - `audio_format_unsupported`: send MP3, WAV, or raw mono PCM declared with `audio/pcm`. A named file must be MP3 or WAV.<br/>
        /// - `audio_too_short`: an audio file is shorter than 1 second, or `audio_duration_ms` is under 1000.<br/>
        /// - `audio_too_long`: an audio file is longer than 5 minutes, `audio_duration_ms` is over 300000, or the files one question plays are longer than 10 minutes in total.<br/>
        /// - `marker_limit_exceeded`: a text marks more than one file. Requests with several files only.<br/>
        /// - `audio_position_unsupported`: a file is marked where it cannot play, an option that is text comes before one that is a file, or a question plays more than 5 files. Requests with several files only.<br/>
        /// - `max_tokens_exceeded`: a question's audio and text are too long together. Shorten its files, its text or the `context`. Requests with several files only.<br/>
        /// - `invalid_request`: a query parameter has a value the endpoint does not accept, or `cursor` is not one the endpoint issued. List runs only.<br/>
        /// **`402 Payment Required`**<br/>
        /// - `payment_required`: the organization has no payment method on file, or has an unpaid invoice.<br/>
        /// **`403 Forbidden`**<br/>
        /// - `forbidden`: the credential does not grant access to this API, or the organization is not permitted to use it.<br/>
        /// **`404 Not Found`**<br/>
        /// - `not_found`: no run with this ID exists in your organization.<br/>
        /// **`413 Content Too Large`**<br/>
        /// - `payload_too_large`: the request body is larger than 25,000,000 bytes: for a decisions request, its `request` part and every audio file together.<br/>
        /// **`415 Unsupported Media Type`**<br/>
        /// - `unsupported_media_type`: the request body is not `multipart/form-data` for a decisions request, or not `application/json` for an input tokens request.<br/>
        /// **`500 Internal Server Error`**<br/>
        /// - `internal_error`: an unexpected error occurred on the server. Retry the request; if it keeps failing, contact support, quoting the `request_id`.<br/>
        /// **`503 Service Unavailable`**<br/>
        /// - `server_busy`: the service is at capacity. Retry after the number of seconds in the `Retry-After` header.
        /// </param>
        /// <param name="message">
        /// A description of the problem for a person. Its wording may change, so switch on `code`.
        /// </param>
        /// <param name="requestId">
        /// The ID of the request that failed. Quote it when contacting support.
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `error`.
        /// </param>
        /// <param name="param">
        /// Where the error was found: a JSON Pointer into the `request` part or the input tokens body, or the name of a part or header. For a field that is missing, unknown or of the wrong type, it can name an enclosing object, such as the question, instead of the field. Omitted when the error has no narrower location than the whole request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ErrorBody(
            global::HumeAI.AudioDecisions.ErrorCode code,
            string message,
            string requestId,
            global::HumeAI.AudioDecisions.ErrorBodyType type,
            string? param)
        {
            this.Type = type;
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Param = param;
            this.RequestId = requestId ?? throw new global::System.ArgumentNullException(nameof(requestId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorBody" /> class.
        /// </summary>
        public ErrorBody()
        {
        }

    }
}