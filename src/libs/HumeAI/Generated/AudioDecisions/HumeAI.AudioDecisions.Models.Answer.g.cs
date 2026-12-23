#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// The answer to one question. `type` names the question's primitive and determines the answer's fields. Treat an unrecognized `type` as unknown rather than as an error.
    /// </summary>
    public readonly partial struct Answer : global::System.IEquatable<Answer>
    {
        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.AnswerDiscriminatorType? Type { get; }

        /// <summary>
        /// The answer to a `noul` question.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.AnswerVariant1? Noul { get; init; }
#else
        public global::HumeAI.AudioDecisions.AnswerVariant1? Noul { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Noul))]
#endif
        public bool IsNoul => Noul != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNoul(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::HumeAI.AudioDecisions.AnswerVariant1? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.AnswerVariant1 PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        /// The answer to a `choice` question.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.AnswerVariant2? Choice { get; init; }
#else
        public global::HumeAI.AudioDecisions.AnswerVariant2? Choice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Choice))]
#endif
        public bool IsChoice => Choice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::HumeAI.AudioDecisions.AnswerVariant2? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.AnswerVariant2 PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        /// The answer to a `score` question.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.AnswerVariant3? Score { get; init; }
#else
        public global::HumeAI.AudioDecisions.AnswerVariant3? Score { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Score))]
#endif
        public bool IsScore => Score != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScore(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::HumeAI.AudioDecisions.AnswerVariant3? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.AnswerVariant3 PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");

        /// <summary>
        /// The answer to a `span` question.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.AnswerVariant4? Span { get; init; }
#else
        public global::HumeAI.AudioDecisions.AnswerVariant4? Span { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Span))]
#endif
        public bool IsSpan => Span != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpan(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::HumeAI.AudioDecisions.AnswerVariant4? value)
        {
            value = Span;
            return IsSpan;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.AnswerVariant4 PickSpan() => Span is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Span' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answer(global::HumeAI.AudioDecisions.AnswerVariant1 value) => new Answer((global::HumeAI.AudioDecisions.AnswerVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.AnswerVariant1?(Answer @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Answer(global::HumeAI.AudioDecisions.AnswerVariant1? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answer FromNoul(global::HumeAI.AudioDecisions.AnswerVariant1? value) => new Answer(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answer(global::HumeAI.AudioDecisions.AnswerVariant2 value) => new Answer((global::HumeAI.AudioDecisions.AnswerVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.AnswerVariant2?(Answer @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Answer(global::HumeAI.AudioDecisions.AnswerVariant2? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answer FromChoice(global::HumeAI.AudioDecisions.AnswerVariant2? value) => new Answer(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answer(global::HumeAI.AudioDecisions.AnswerVariant3 value) => new Answer((global::HumeAI.AudioDecisions.AnswerVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.AnswerVariant3?(Answer @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Answer(global::HumeAI.AudioDecisions.AnswerVariant3? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answer FromScore(global::HumeAI.AudioDecisions.AnswerVariant3? value) => new Answer(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answer(global::HumeAI.AudioDecisions.AnswerVariant4 value) => new Answer((global::HumeAI.AudioDecisions.AnswerVariant4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.AnswerVariant4?(Answer @this) => @this.Span;

        /// <summary>
        ///
        /// </summary>
        public Answer(global::HumeAI.AudioDecisions.AnswerVariant4? value)
        {
            Span = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answer FromSpan(global::HumeAI.AudioDecisions.AnswerVariant4? value) => new Answer(value);

        /// <summary>
        ///
        /// </summary>
        public Answer(
            global::HumeAI.AudioDecisions.AnswerDiscriminatorType? type,
            global::HumeAI.AudioDecisions.AnswerVariant1? noul,
            global::HumeAI.AudioDecisions.AnswerVariant2? choice,
            global::HumeAI.AudioDecisions.AnswerVariant3? score,
            global::HumeAI.AudioDecisions.AnswerVariant4? span
            )
        {
            Type = type;

            Noul = noul;
            Choice = choice;
            Score = score;
            Span = span;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Span as object ??
            Score as object ??
            Choice as object ??
            Noul as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Noul?.ToString() ??
            Choice?.ToString() ??
            Score?.ToString() ??
            Span?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNoul && !IsChoice && !IsScore && !IsSpan || !IsNoul && IsChoice && !IsScore && !IsSpan || !IsNoul && !IsChoice && IsScore && !IsSpan || !IsNoul && !IsChoice && !IsScore && IsSpan;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::HumeAI.AudioDecisions.AnswerVariant1, TResult>? noul = null,
            global::System.Func<global::HumeAI.AudioDecisions.AnswerVariant2, TResult>? choice = null,
            global::System.Func<global::HumeAI.AudioDecisions.AnswerVariant3, TResult>? score = null,
            global::System.Func<global::HumeAI.AudioDecisions.AnswerVariant4, TResult>? span = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0 && noul != null)
            {
                return noul(__value0);
            }
            else if (Choice is { } __value1 && choice != null)
            {
                return choice(__value1);
            }
            else if (Score is { } __value2 && score != null)
            {
                return score(__value2);
            }
            else if (Span is { } __value3 && span != null)
            {
                return span(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant1>? noul = null,

            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant2>? choice = null,

            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant3>? score = null,

            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant4>? span = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
            else if (Span is { } __value3)
            {
                span?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant1>? noul = null,
            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant2>? choice = null,
            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant3>? score = null,
            global::System.Action<global::HumeAI.AudioDecisions.AnswerVariant4>? span = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Noul is { } __value0)
            {
                noul?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
            else if (Span is { } __value3)
            {
                span?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Noul,
                typeof(global::HumeAI.AudioDecisions.AnswerVariant1),
                Choice,
                typeof(global::HumeAI.AudioDecisions.AnswerVariant2),
                Score,
                typeof(global::HumeAI.AudioDecisions.AnswerVariant3),
                Span,
                typeof(global::HumeAI.AudioDecisions.AnswerVariant4),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Answer other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.AnswerVariant1?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.AnswerVariant2?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.AnswerVariant3?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.AnswerVariant4?>.Default.Equals(Span, other.Span)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Answer obj1, Answer obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Answer>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Answer obj1, Answer obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Answer o && Equals(o);
        }
    }
}
