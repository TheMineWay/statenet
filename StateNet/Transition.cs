using StateNet.Info;
using StateNet.States;

namespace StateNet {
    /// <summary>Describes a possible move to another state and the conditions for taking it.</summary>
    public class Transition<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        /// <summary>Handles a transition after it has been selected.</summary>
        public delegate void OnTransitionEvent(TransitionInfo<S, A, C> transitionInfo);

        /// <summary>Gets the identifier of the destination state.</summary>
        public readonly S targetState;
        private readonly CallbackList<TransitionInfo<S, A, C>> onTransition = new();

        /// <summary>Creates a transition to a state identifier with an optional completion callback.</summary>
        public Transition(S targetState, OnTransitionEvent? onTransition = null) {
            this.targetState = targetState;
            if (onTransition != null)
                this.onTransition.Add(onTransition, onTransition.Invoke);
        }

        /// <summary>Creates a transition to a state identifier with an asynchronous completion callback.</summary>
        public Transition(S targetState, Func<TransitionInfo<S, A, C>, Task> onTransition) : this(targetState)
        {
            this.onTransition.Add(onTransition);
        }

        /// <summary>Creates a transition to a state with an optional completion callback.</summary>
        public Transition(State<S, A, C> targetState, OnTransitionEvent? onTransition = null)
            : this(targetState.name, onTransition) { }

        /// <summary>Creates a transition to a state with an asynchronous completion callback.</summary>
        public Transition(State<S, A, C> targetState, Func<TransitionInfo<S, A, C>, Task> onTransition)
            : this(targetState.name, onTransition) { }

        #region API

        /// <summary>Runs callbacks attached to the selected transition.</summary>
        internal void Transitate(TransitionInfo<S, A, C> transitionInfo) => onTransition.Invoke(transitionInfo);

        // Conditionals

        private readonly List<Func<TransitionInfo<S, A, C>, TransitionEvaluationCache, bool>> conditions = [];
        /// <summary>Adds a condition that must pass before this transition can be selected.</summary>
        public Transition<S, A, C> When(Func<TransitionInfo<S, A, C>, bool> conditionFn)
        {
            conditions.Add((transitionInfo, _) => conditionFn(transitionInfo));
            return this;
        }

        /// <summary>Adds an internal condition that can share values during one transition selection.</summary>
        internal Transition<S, A, C> When(Func<TransitionInfo<S, A, C>, TransitionEvaluationCache, bool> conditionFn)
        {
            conditions.Add(conditionFn);
            return this;
        }

        /// <summary>Checks whether every registered condition accepts the transition.</summary>
        internal bool Evaluate(TransitionInfo<S, A, C> transitionInfo, TransitionEvaluationCache evaluationCache)
        {
            foreach (var condition in conditions)
            {
                if (!condition(transitionInfo, evaluationCache)) return false;
            }
            return true;
        }

        /// <summary>Indicates whether this transition has any selection conditions.</summary>
        public bool IsConditional() => conditions.Count > 0;

        #endregion
    }

    /// <summary>Caches branch selector results for the duration of one transition selection.</summary>
    internal sealed class TransitionEvaluationCache
    {
        private readonly Dictionary<object, object?> values = [];

        /// <summary>Evaluates a selector once per key and returns its result for subsequent lookups.</summary>
        public V GetOrEvaluate<V>(object key, Func<V> evaluate)
        {
            if (values.TryGetValue(key, out var value)) return (V)value!;

            var result = evaluate();
            values.Add(key, result);
            return result;
        }
    }
}
