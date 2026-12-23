
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The primitive of the question answered. Always `score`.
    /// </summary>
    public enum AnswerVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnswerVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnswerVariant3Type value)
        {
            return value switch
            {
                AnswerVariant3Type.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnswerVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "score" => AnswerVariant3Type.Score,
                _ => null,
            };
        }
    }
}