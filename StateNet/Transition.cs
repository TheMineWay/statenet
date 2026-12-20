using StateNet.Info;
using StateNet.States;

namespace StateNet {
    public class Transition<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        public delegate void OnTransitionEvent(TransitionInfo<S, A, C> transitionInfo);

        public readonly S targetState;

        #region Initialization

        public Transition(S targetState, OnTransitionEvent? onTransition = null) {
            this.targetState = targetState;
            _init(onTransition);
        }

        public Transition(State<S, A, C> targetState, OnTransitionEvent? onTransition = null)
        {
            this.targetState = targetState.name;
            _init(onTransition);
        }

        private void _init(OnTransitionEvent? onTransition = null) {
            // Register default events
            if (onTransition != null) this.onTransition += onTransition;
        }

        #endregion

        #region Events

        private OnTransitionEvent? onTransition;
        private void InvokeOnTransition(TransitionInfo<S,A,C> transitionInfo) => onTransition?.Invoke(transitionInfo);

        #endregion

        #region API

        internal void Transitate(TransitionInfo<S, A, C> transitionInfo)
        {
            InvokeOnTransition(transitionInfo);
        }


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
