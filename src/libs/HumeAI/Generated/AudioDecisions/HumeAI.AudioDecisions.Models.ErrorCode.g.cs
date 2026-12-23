
#nullable enable

namespace HumeAI.AudioDecisions
{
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
    public enum ErrorCode
    {
        /// <summary>
        /// the audio file could not be decoded.
        /// </summary>
        AudioDecodeFailed,
        /// <summary>
        /// send MP3, WAV, or raw mono PCM declared with `audio/pcm`. A named file must be MP3 or WAV.
        /// </summary>
        AudioFormatUnsupported,
        /// <summary>
        /// a file is marked where it cannot play, an option that is text comes before one that is a file, or a question plays more than 5 files. Requests with several files only.
        /// </summary>
        AudioPositionUnsupported,
        /// <summary>
        /// an audio file is longer than 5 minutes, `audio_duration_ms` is over 300000, or the files one question plays are longer than 10 minutes in total.
        /// </summary>
        AudioTooLong,
        /// <summary>
        /// an audio file is shorter than 1 second, or `audio_duration_ms` is under 1000.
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
        /// a text marks more than one file. Requests with several files only.
        /// </summary>
        MarkerLimitExceeded,
        /// <summary>
        /// a question's audio and text are too long together. Shorten its files, its text or the `context`. Requests with several files only.
        /// </summary>
        MaxTokensExceeded,
        /// <summary>
        /// the request body is malformed or does not match the schema outside a question, for example because a decisions request has no `request` part, no audio file or more than one part named `file`, or an input tokens request has neither `audio_duration_ms` nor `files`. In a request with several files, also when a part name is not valid, no question marks one of the files, or the files or groups of questions are over the limit.
        /// </summary>
        MessageInvalid,
        /// <summary>
        /// no run with this ID exists in your organization.
        /// </summary>
        NotFound,
        /// <summary>
        /// the request body is larger than 25,000,000 bytes: for a decisions request, its `request` part and every audio file together.
        /// </summary>
        PayloadTooLarge,
        /// <summary>
        /// the organization has no payment method on file, or has an unpaid invoice.
        /// </summary>
        PaymentRequired,
        /// <summary>
        /// a question is invalid, including when it does not match the schema, for example because it has duplicate option names or fewer than two options. In a request with several files, also when it marks no file or one that was not uploaded.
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
                ErrorCode.AudioPositionUnsupported => "audio_position_unsupported",
                ErrorCode.AudioTooLong => "audio_too_long",
                ErrorCode.AudioTooShort => "audio_too_short",
                ErrorCode.Forbidden => "forbidden",
                ErrorCode.InternalError => "internal_error",
                ErrorCode.InvalidRequest => "invalid_request",
                ErrorCode.MarkerLimitExceeded => "marker_limit_exceeded",
                ErrorCode.MaxTokensExceeded => "max_tokens_exceeded",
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
                "audio_position_unsupported" => ErrorCode.AudioPositionUnsupported,
                "audio_too_long" => ErrorCode.AudioTooLong,
                "audio_too_short" => ErrorCode.AudioTooShort,
                "forbidden" => ErrorCode.Forbidden,
                "internal_error" => ErrorCode.InternalError,
                "invalid_request" => ErrorCode.InvalidRequest,
                "marker_limit_exceeded" => ErrorCode.MarkerLimitExceeded,
                "max_tokens_exceeded" => ErrorCode.MaxTokensExceeded,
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