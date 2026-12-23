
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The primitive of the question answered. Always `span`.
    /// </summary>
    public enum AnswerVariant4Type
    {
        /// <summary>
        ///
        /// </summary>
        Span,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnswerVariant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnswerVariant4Type value)
        {
            return value switch
            {
                AnswerVariant4Type.Span => "span",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnswerVariant4Type? ToEnum(string value)
        {
            return value switch
            {
                "span" => AnswerVariant4Type.Span,
                _ => null,
            };
        }
    }
}