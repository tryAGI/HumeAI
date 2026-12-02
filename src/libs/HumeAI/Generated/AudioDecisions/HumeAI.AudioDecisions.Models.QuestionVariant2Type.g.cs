
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The question's primitive. Always `choice`.
    /// </summary>
    public enum QuestionVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuestionVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuestionVariant2Type value)
        {
            return value switch
            {
                QuestionVariant2Type.Choice => "choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuestionVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "choice" => QuestionVariant2Type.Choice,
                _ => null,
            };
        }
    }
}