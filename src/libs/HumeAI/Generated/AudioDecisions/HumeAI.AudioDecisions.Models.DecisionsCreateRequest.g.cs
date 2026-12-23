
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsCreateRequest
    {
        /// <summary>
        /// The `request` part: the questions to answer and optional context.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HumeAI.AudioDecisions.DecisionsRequest Request { get; set; }

        /// <summary>
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        public byte[]? File { get; set; }

        /// <summary>
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        public string? Filename { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsCreateRequest" /> class.
        /// </summary>
        /// <param name="request">
        /// The `request` part: the questions to answer and optional context.
        /// </param>
        /// <param name="file">
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
        /// </param>
        /// <param name="filename">
        /// The audio of a request with one file: an MP3, WAV, or raw mono PCM recording. For PCM, set the part’s content type to `audio/pcm` with `rate` and `channels=1`. Do not send it with named files.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsCreateRequest(
            global::HumeAI.AudioDecisions.DecisionsRequest request,
            byte[]? file,
            string? filename)
        {
            this.Request = request ?? throw new global::System.ArgumentNullException(nameof(request));
            this.File = file;
            this.Filename = filename;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsCreateRequest" /> class.
        /// </summary>
        public DecisionsCreateRequest()
        {
        }

    }
}