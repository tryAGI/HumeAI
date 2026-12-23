
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The primitive of the question answered. Always `noul`.
    /// </summary>
    public enum AnswerVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Noul,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnswerVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnswerVariant1Type value)
        {
            return value switch
            {
                AnswerVariant1Type.Noul => "noul",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnswerVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "noul" => AnswerVariant1Type.Noul,
                _ => null,
            };
        }
    }
}