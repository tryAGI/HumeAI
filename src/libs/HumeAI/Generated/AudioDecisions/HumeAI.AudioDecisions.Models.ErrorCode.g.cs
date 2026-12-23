
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// What went wrong, grouped by the HTTP status it is returned with.<br/>
    /// **`400 Bad Request`**: something in the request needs correcting.<br/>
    /// - `message_invalid`: the request body is malformed or does not match the schema outside a question, for example because a decisions request has no `request` part, or no `file` part or more than one, or an input tokens request has no `audio_duration_ms`.<br/>
    /// - `question_invalid`: a question is invalid, including when it does not match the schema, for example because it has duplicate option names or fewer than two options.<br/>
    /// - `audio_decode_failed`: the audio file could not be decoded.<br/>
    /// - `audio_format_unsupported`: the audio file is not MP3 or WAV.<br/>
    /// - `audio_too_short`: the audio is shorter than 1 second, or `audio_duration_ms` is under 1000.<br/>
    /// - `audio_too_long`: the audio is longer than 5 minutes, or `audio_duration_ms` is over 300000.<br/>
    /// - `invalid_request`: a query parameter has a value the endpoint does not accept, or `cursor` is not one the endpoint issued. List runs only.<br/>
    /// **`402 Payment Required`**<br/>
    /// - `payment_required`: the organization has no payment method on file, or has an unpaid invoice.<br/>
    /// **`403 Forbidden`**<br/>
    /// - `forbidden`: the credential does not grant access to this API, or the organization is not permitted to use it.<br/>
    /// **`404 Not Found`**<br/>
    /// - `not_found`: no run with this ID exists in your organization.<br/>
    /// **`413 Content Too Large`**<br/>
    /// - `payload_too_large`: the request body is larger than 25,000,000 bytes: for a decisions request, its `request` and `file` parts together.<br/>
    /// **`415 Unsupported Media Type`**<br/>
    /// - `unsupported_media_type`: the request body is not `multipart/form-data` for a decisions request, or not `application/json` for an input tokens request.<br/>
    /// **`500 Internal Server Error`**<br/>
    /// - `internal_error`: an unexpected error occurred on the server. Retry the request; if it keeps failing, contact support, quoting the `request_id`.<br/>
    /// **`503 Service Unavailable`**<br/>
    /// - `server_busy`: the service is at capacity. Retry after the number of seconds in the `Retry-After` header.
    /// </summary>
    public enum ErrorCode
    {
        /// <summary>
        /// the audio file could not be decoded.
        /// </summary>
        AudioDecodeFailed,
        /// <summary>
        /// the audio file is not MP3 or WAV.
        /// </summary>
        AudioFormatUnsupported,
        /// <summary>
        /// the audio is longer than 5 minutes, or `audio_duration_ms` is over 300000.
        /// </summary>
        AudioTooLong,
        /// <summary>
        /// the audio is shorter than 1 second, or `audio_duration_ms` is under 1000.
        /// </summary>
        AudioTooShort,
        /// <summary>
        /// the credential does not grant access to this API, or the organization is not permitted to use it.
        /// </summary>
        Forbidden,
        /// <summary>
        /// an unexpected error occurred on the server. Retry the request; if it keeps failing, contact support, quoting the `request_id`.
        /// </summary>
        InternalError,
        /// <summary>
        /// a query parameter has a value the endpoint does not accept, or `cursor` is not one the endpoint issued. List runs only.
        /// </summary>
        InvalidRequest,
        /// <summary>
        /// the request body is malformed or does not match the schema outside a question, for example because a decisions request has no `request` part, or no `file` part or more than one, or an input tokens request has no `audio_duration_ms`.
        /// </summary>
        MessageInvalid,
        /// <summary>
        /// no run with this ID exists in your organization.
        /// </summary>
        NotFound,
        /// <summary>
        /// the request body is larger than 25,000,000 bytes: for a decisions request, its `request` and `file` parts together.
        /// </summary>
        PayloadTooLarge,
        /// <summary>
        /// the organization has no payment method on file, or has an unpaid invoice.
        /// </summary>
        PaymentRequired,
        /// <summary>
        /// a question is invalid, including when it does not match the schema, for example because it has duplicate option names or fewer than two options.
        /// </summary>
        QuestionInvalid,
        /// <summary>
        /// the service is at capacity. Retry after the number of seconds in the `Retry-After` header.
        /// </summary>
        ServerBusy,
        /// <summary>
        /// the request body is not `multipart/form-data` for a decisions request, or not `application/json` for an input tokens request.
        /// </summary>
        UnsupportedMediaType,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorCode value)
        {
            return value switch
            {
                ErrorCode.AudioDecodeFailed => "audio_decode_failed",
                ErrorCode.AudioFormatUnsupported => "audio_format_unsupported",
                ErrorCode.AudioTooLong => "audio_too_long",
                ErrorCode.AudioTooShort => "audio_too_short",
                ErrorCode.Forbidden => "forbidden",
                ErrorCode.InternalError => "internal_error",
                ErrorCode.InvalidRequest => "invalid_request",
                ErrorCode.MessageInvalid => "message_invalid",
                ErrorCode.NotFound => "not_found",
                ErrorCode.PayloadTooLarge => "payload_too_large",
                ErrorCode.PaymentRequired => "payment_required",
                ErrorCode.QuestionInvalid => "question_invalid",
                ErrorCode.ServerBusy => "server_busy",
                ErrorCode.UnsupportedMediaType => "unsupported_media_type",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "audio_decode_failed" => ErrorCode.AudioDecodeFailed,
                "audio_format_unsupported" => ErrorCode.AudioFormatUnsupported,
                "audio_too_long" => ErrorCode.AudioTooLong,
                "audio_too_short" => ErrorCode.AudioTooShort,
                "forbidden" => ErrorCode.Forbidden,
                "internal_error" => ErrorCode.InternalError,
                "invalid_request" => ErrorCode.InvalidRequest,
                "message_invalid" => ErrorCode.MessageInvalid,
                "not_found" => ErrorCode.NotFound,
                "payload_too_large" => ErrorCode.PayloadTooLarge,
                "payment_required" => ErrorCode.PaymentRequired,
                "question_invalid" => ErrorCode.QuestionInvalid,
                "server_busy" => ErrorCode.ServerBusy,
                "unsupported_media_type" => ErrorCode.UnsupportedMediaType,
                _ => null,
            };
        }
    }
}