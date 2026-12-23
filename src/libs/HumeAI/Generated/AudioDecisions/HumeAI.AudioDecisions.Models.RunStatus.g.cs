
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// How a run ended: `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
    /// </summary>
    public enum RunStatus
    {
        /// <summary>
        /// `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </summary>
        Ended,
        /// <summary>
        /// `ended` if it returned answers, and `errored` if it returned none because inference failed or the client closed the connection first.
        /// </summary>
        Errored,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RunStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RunStatus value)
        {
            return value switch
            {
                RunStatus.Ended => "ended",
                RunStatus.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RunStatus? ToEnum(string value)
        {
            return value switch
            {
                "ended" => RunStatus.Ended,
                "errored" => RunStatus.Errored,
                _ => null,
            };
        }
    }
}