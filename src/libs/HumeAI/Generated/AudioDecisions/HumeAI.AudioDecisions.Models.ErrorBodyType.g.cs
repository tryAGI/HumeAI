
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The type of the object. Always `error`.
    /// </summary>
    public enum ErrorBodyType
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorBodyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorBodyType value)
        {
            return value switch
            {
                ErrorBodyType.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorBodyType? ToEnum(string value)
        {
            return value switch
            {
                "error" => ErrorBodyType.Error,
                _ => null,
            };
        }
    }
}