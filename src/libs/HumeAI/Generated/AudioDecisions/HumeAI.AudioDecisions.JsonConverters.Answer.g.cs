#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace HumeAI.AudioDecisions.JsonConverters
{
    /// <inheritdoc />
    public class AnswerJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::HumeAI.AudioDecisions.Answer>
    {
        /// <inheritdoc />
        public override global::HumeAI.AudioDecisions.Answer Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::HumeAI.AudioDecisions.AnswerDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::HumeAI.AudioDecisions.AnswerVariant1? noul = default;
            if (discriminator?.Type == global::HumeAI.AudioDecisions.AnswerDiscriminatorType.Noul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::HumeAI.AudioDecisions.AnswerVariant1)}");
                noul = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::HumeAI.AudioDecisions.AnswerVariant2? choice = default;
            if (discriminator?.Type == global::HumeAI.AudioDecisions.AnswerDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant2> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::HumeAI.AudioDecisions.AnswerVariant2)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::HumeAI.AudioDecisions.AnswerVariant3? score = default;
            if (discriminator?.Type == global::HumeAI.AudioDecisions.AnswerDiscriminatorType.Score)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant3> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::HumeAI.AudioDecisions.AnswerVariant3)}");
                score = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::HumeAI.AudioDecisions.AnswerVariant4? span = default;
            if (discriminator?.Type == global::HumeAI.AudioDecisions.AnswerDiscriminatorType.Span)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant4> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::HumeAI.AudioDecisions.AnswerVariant4)}");
                span = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::HumeAI.AudioDecisions.Answer(
                discriminator?.Type,
                noul,

                choice,

                score,

                span
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::HumeAI.AudioDecisions.Answer value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNoul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::HumeAI.AudioDecisions.AnswerVariant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNoul(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::HumeAI.AudioDecisions.AnswerVariant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScore)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::HumeAI.AudioDecisions.AnswerVariant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScore(), typeInfo);
            }
            else if (value.IsSpan)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::HumeAI.AudioDecisions.AnswerVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::HumeAI.AudioDecisions.AnswerVariant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::HumeAI.AudioDecisions.AnswerVariant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSpan(), typeInfo);
            }
        }
    }
}