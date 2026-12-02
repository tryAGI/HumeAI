
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The primitive of the question answered. Always `choice`.
    /// </summary>
    public enum AnswerVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnswerVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnswerVariant2Type value)
        {
            return value switch
            {
                AnswerVariant2Type.Choice => "choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnswerVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "choice" => AnswerVariant2Type.Choice,
                _ => null,
            };
        }
    }
}