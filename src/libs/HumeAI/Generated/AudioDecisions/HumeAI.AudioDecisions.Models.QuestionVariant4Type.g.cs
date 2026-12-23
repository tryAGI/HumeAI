
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The question's primitive. Always `span`.
    /// </summary>
    public enum QuestionVariant4Type
    {
        /// <summary>
        ///
        /// </summary>
        Span,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuestionVariant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuestionVariant4Type value)
        {
            return value switch
            {
                QuestionVariant4Type.Span => "span",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuestionVariant4Type? ToEnum(string value)
        {
            return value switch
            {
                "span" => QuestionVariant4Type.Span,
                _ => null,
            };
        }
    }
}