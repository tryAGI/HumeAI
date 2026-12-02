
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The question's primitive. Always `noul`.
    /// </summary>
    public enum QuestionVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Noul,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuestionVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuestionVariant1Type value)
        {
            return value switch
            {
                QuestionVariant1Type.Noul => "noul",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuestionVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "noul" => QuestionVariant1Type.Noul,
                _ => null,
            };
        }
    }
}