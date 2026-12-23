
#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant1TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant1TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant2TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant2TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant3TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant3TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant4TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionVariant4TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionDiscriminatorTypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionDiscriminatorTypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant1TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant1TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant2TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant2TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant3TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant3TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant4TypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerVariant4TypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerDiscriminatorTypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerDiscriminatorTypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorCodeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorCodeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorBodyTypeJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.ErrorBodyTypeNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.RunStatusJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.RunStatusNullableJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.QuestionJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.AnswerJsonConverter),

            typeof(global::HumeAI.AudioDecisions.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AudioDecisionsSourceGenerationContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.NoulCriteria))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Criterion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Question), TypeInfoPropertyName = "Question2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant1Type), TypeInfoPropertyName = "QuestionVariant1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant2Type), TypeInfoPropertyName = "QuestionVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Criterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant3Type), TypeInfoPropertyName = "QuestionVariant3Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionVariant4Type), TypeInfoPropertyName = "QuestionVariant4Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.QuestionDiscriminatorType), TypeInfoPropertyName = "QuestionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Question>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.DecisionsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Span))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Answer), TypeInfoPropertyName = "Answer2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant1Type), TypeInfoPropertyName = "AnswerVariant1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant2Type), TypeInfoPropertyName = "AnswerVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant3Type), TypeInfoPropertyName = "AnswerVariant3Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerVariant4Type), TypeInfoPropertyName = "AnswerVariant4Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.Span>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.AnswerDiscriminatorType), TypeInfoPropertyName = "AnswerDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.Answer>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Received))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.DecisionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.ErrorCode), TypeInfoPropertyName = "ErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.ErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.ErrorBodyType), TypeInfoPropertyName = "ErrorBodyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.GatewayError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.FileDuration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.InputTokensRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::HumeAI.AudioDecisions.FileDuration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.InputTokensResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.RunStatus), TypeInfoPropertyName = "RunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.RunReceived))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.RunSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.RunsPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::HumeAI.AudioDecisions.RunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.Run))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::HumeAI.AudioDecisions.DecisionsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::HumeAI.AudioDecisions.Criterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::HumeAI.AudioDecisions.Span>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::HumeAI.AudioDecisions.RunSummary>))]
    public sealed partial class AudioDecisionsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}