
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The question's primitive. Always `score`.
    /// </summary>
    public enum QuestionVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuestionVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuestionVariant3Type value)
        {
            return value switch
            {
                QuestionVariant3Type.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuestionVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "score" => QuestionVariant3Type.Score,
                _ => null,
            };
        }
    }
}