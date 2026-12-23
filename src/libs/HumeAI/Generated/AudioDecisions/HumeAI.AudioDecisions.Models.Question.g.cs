#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace HumeAI.AudioDecisions
{
    /// <summary>
    /// A question. `type` names its primitive, which determines the question's options and the structure of its answer.
    /// </summary>
    public readonly partial struct Question : global::System.IEquatable<Question>
    {
        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.QuestionDiscriminatorType? Type { get; }

        /// <summary>
        /// Asks a yes or no question. Optionally, say what counts as yes or no in `criteria`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.QuestionVariant1? Noul { get; init; }
#else
        public global::HumeAI.AudioDecisions.QuestionVariant1? Noul { get; }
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
            out global::HumeAI.AudioDecisions.QuestionVariant1? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.QuestionVariant1 PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        /// Asks which of two or more unordered options applies. The question can hold up to 2,000 characters in total, counting `instructions` and every option's `name` and `description`. A question over the total is rejected with `question_invalid`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.QuestionVariant2? Choice { get; init; }
#else
        public global::HumeAI.AudioDecisions.QuestionVariant2? Choice { get; }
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
            out global::HumeAI.AudioDecisions.QuestionVariant2? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.QuestionVariant2 PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        /// Asks where the audio falls on a scale of two or more ordered levels.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.QuestionVariant3? Score { get; init; }
#else
        public global::HumeAI.AudioDecisions.QuestionVariant3? Score { get; }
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
            out global::HumeAI.AudioDecisions.QuestionVariant3? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.QuestionVariant3 PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");

        /// <summary>
        /// Asks when an event occurs in the audio. Send it in a request with one file, uploaded as `file`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::HumeAI.AudioDecisions.QuestionVariant4? Span { get; init; }
#else
        public global::HumeAI.AudioDecisions.QuestionVariant4? Span { get; }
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
            out global::HumeAI.AudioDecisions.QuestionVariant4? value)
        {
            value = Span;
            return IsSpan;
        }

        /// <summary>
        ///
        /// </summary>
        public global::HumeAI.AudioDecisions.QuestionVariant4 PickSpan() => Span is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Span' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Question(global::HumeAI.AudioDecisions.QuestionVariant1 value) => new Question((global::HumeAI.AudioDecisions.QuestionVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.QuestionVariant1?(Question @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Question(global::HumeAI.AudioDecisions.QuestionVariant1? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Question FromNoul(global::HumeAI.AudioDecisions.QuestionVariant1? value) => new Question(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Question(global::HumeAI.AudioDecisions.QuestionVariant2 value) => new Question((global::HumeAI.AudioDecisions.QuestionVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.QuestionVariant2?(Question @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Question(global::HumeAI.AudioDecisions.QuestionVariant2? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Question FromChoice(global::HumeAI.AudioDecisions.QuestionVariant2? value) => new Question(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Question(global::HumeAI.AudioDecisions.QuestionVariant3 value) => new Question((global::HumeAI.AudioDecisions.QuestionVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.QuestionVariant3?(Question @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Question(global::HumeAI.AudioDecisions.QuestionVariant3? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Question FromScore(global::HumeAI.AudioDecisions.QuestionVariant3? value) => new Question(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Question(global::HumeAI.AudioDecisions.QuestionVariant4 value) => new Question((global::HumeAI.AudioDecisions.QuestionVariant4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::HumeAI.AudioDecisions.QuestionVariant4?(Question @this) => @this.Span;

        /// <summary>
        ///
        /// </summary>
        public Question(global::HumeAI.AudioDecisions.QuestionVariant4? value)
        {
            Span = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Question FromSpan(global::HumeAI.AudioDecisions.QuestionVariant4? value) => new Question(value);

        /// <summary>
        ///
        /// </summary>
        public Question(
            global::HumeAI.AudioDecisions.QuestionDiscriminatorType? type,
            global::HumeAI.AudioDecisions.QuestionVariant1? noul,
            global::HumeAI.AudioDecisions.QuestionVariant2? choice,
            global::HumeAI.AudioDecisions.QuestionVariant3? score,
            global::HumeAI.AudioDecisions.QuestionVariant4? span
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
            global::System.Func<global::HumeAI.AudioDecisions.QuestionVariant1, TResult>? noul = null,
            global::System.Func<global::HumeAI.AudioDecisions.QuestionVariant2, TResult>? choice = null,
            global::System.Func<global::HumeAI.AudioDecisions.QuestionVariant3, TResult>? score = null,
            global::System.Func<global::HumeAI.AudioDecisions.QuestionVariant4, TResult>? span = null,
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
            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant1>? noul = null,

            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant2>? choice = null,

            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant3>? score = null,

            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant4>? span = null,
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
            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant1>? noul = null,
            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant2>? choice = null,
            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant3>? score = null,
            global::System.Action<global::HumeAI.AudioDecisions.QuestionVariant4>? span = null,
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
                typeof(global::HumeAI.AudioDecisions.QuestionVariant1),
                Choice,
                typeof(global::HumeAI.AudioDecisions.QuestionVariant2),
                Score,
                typeof(global::HumeAI.AudioDecisions.QuestionVariant3),
                Span,
                typeof(global::HumeAI.AudioDecisions.QuestionVariant4),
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
        public bool Equals(Question other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.QuestionVariant1?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.QuestionVariant2?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.QuestionVariant3?>.Default.Equals(Score, other.Score) &&
                global::System.Collections.Generic.EqualityComparer<global::HumeAI.AudioDecisions.QuestionVariant4?>.Default.Equals(Span, other.Span)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Question obj1, Question obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Question>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Question obj1, Question obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Question o && Equals(o);
        }
    }
}
