using StateNet.Info;
using StateNet.States;

namespace StateNet {
    public class Transition<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        public delegate void OnTransitionEvent(TransitionInfo<S, A, C> transitionInfo);

        public readonly S targetState;
        private readonly CallbackList<TransitionInfo<S, A, C>> onTransition = new();

        public Transition(S targetState, OnTransitionEvent? onTransition = null) {
            this.targetState = targetState;
            if (onTransition != null)
                this.onTransition.Add(onTransition, onTransition.Invoke);
        }

        public Transition(S targetState, Func<TransitionInfo<S, A, C>, Task> onTransition) : this(targetState)
        {
            this.onTransition.Add(onTransition);
        }

        public Transition(State<S, A, C> targetState, OnTransitionEvent? onTransition = null)
            : this(targetState.name, onTransition) { }

        public Transition(State<S, A, C> targetState, Func<TransitionInfo<S, A, C>, Task> onTransition)
            : this(targetState.name, onTransition) { }

        #region API

        internal void Transitate(TransitionInfo<S, A, C> transitionInfo) => onTransition.Invoke(transitionInfo);

        // Conditionals

        private readonly List<Func<TransitionInfo<S, A, C>, bool>> conditions = [];
        public Transition<S, A, C> When(Func<TransitionInfo<S, A, C>, bool> conditionFn)
        {
            conditions.Add(conditionFn);
            return this;
        }

        internal bool Evaluate(TransitionInfo<S, A, C> transitionInfo)
        {
            foreach (var condition in conditions)
            {
                if (!condition(transitionInfo)) return false;
            }
            return true;
        }

        public bool IsConditional() => conditions.Count > 0;

        #endregion
    }
}
