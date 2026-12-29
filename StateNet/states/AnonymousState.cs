using StateNet.Info;

namespace StateNet.States
{
    public class AnonymousState<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {

        public delegate void OnStateEvent(TransitionInfo<S, A, C> transitionInfo);

        private readonly Dictionary<A, List<Transition<S, A, C>>> transitions = [];
        internal AnonymousState(Dictionary<A, List<Transition<S, A, C>>>? transitions = null, OnStateEvent? onEnter = null, OnStateEvent? onExit = null, OnStateEvent? onBeforeEnter = null, OnStateEvent? onBeforeExit = null)
        {
            if (transitions != null) this.transitions = transitions;

            // Register default events
            if (onEnter != null) OnEnterEvent += onEnter;
            if (onExit != null) OnExitEvent += onExit;
            if (onBeforeEnter != null) BeforeEnterEvent += onBeforeEnter;
            if (onBeforeExit != null) BeforeExitEvent += onBeforeExit;
        }

        #region Events

        private event OnStateEvent? OnEnterEvent;
        internal void InvokeOnEnter(TransitionInfo<S, A, C> transitionInfo) => OnEnterEvent?.Invoke(transitionInfo);

        private event OnStateEvent? OnExitEvent;
        internal void InvokeOnExit(TransitionInfo<S, A, C> transitionInfo) => OnExitEvent?.Invoke(transitionInfo);

        private event OnStateEvent? BeforeEnterEvent;
        internal void InvokeBeforeEnter(TransitionInfo<S, A, C> transitionInfo) => BeforeEnterEvent?.Invoke(transitionInfo);

        private event OnStateEvent? BeforeExitEvent;
        internal void InvokeBeforeExit(TransitionInfo<S, A, C> transitionInfo) => BeforeExitEvent?.Invoke(transitionInfo);

        #endregion

        #region Transitions API

        public Transition<S, A, C> AddTransition(A action, State<S, A, C> targetState, Transition<S, A, C>.OnTransitionEvent? onTransition = null) =>
            AddTransition(action, new Transition<S, A, C>(targetState, onTransition));

        public Transition<S, A, C> AddTransition(A action, S targetStateName, Transition<S, A, C>.OnTransitionEvent? onTransition = null) =>
            AddTransition(action, new Transition<S, A, C>(targetStateName, onTransition));

        public Transition<S, A, C> AddTransition(A action, Transition<S, A, C> transition)
        {
            if (!transitions.ContainsKey(action)) transitions[action] = [];
            transitions[action].Add(transition);
            return transition;
        }

        public AnonymousState<S, A, C> RemoveTransitions(A action)
        {
            transitions.Remove(action);
            return this;
        }

        public List<Transition<S, A, C>>? GetTransitions(A action) {
            transitions.TryGetValue(action, out List<Transition<S, A, C>>? value);
            return value;
        }

        #endregion

        #region Events API

        public AnonymousState<S, A, C> OnEnter(OnStateEvent callback)
        {
            OnEnterEvent += callback;
            return this;
        }

        public AnonymousState<S, A, C> OnExit(OnStateEvent callback)
        {
            OnExitEvent += callback;
            return this;
        }

        public AnonymousState<S, A, C> OnBeforeEnter(OnStateEvent callback)
        {
            BeforeEnterEvent += callback;
            return this;
        }

        public AnonymousState<S, A, C> OnBeforeExit(OnStateEvent callback)
        {
            BeforeExitEvent += callback;
            return this;
        }

        public AnonymousState<S, A, C> RemoveOnEnter(OnStateEvent callback)
        {
            OnEnterEvent -= callback;
            return this;
        }

        public AnonymousState<S, A, C> RemoveOnExit(OnStateEvent callback)
        {
            OnExitEvent -= callback;
            return this;
        }

        public AnonymousState<S, A, C> RemoveOnBeforeEnter(OnStateEvent callback)
        {
            BeforeEnterEvent -= callback;
            return this;
        }

        public AnonymousState<S, A, C> RemoveOnBeforeExit(OnStateEvent callback)
        {
            BeforeExitEvent -= callback;
            return this;
        }

        #endregion

        #region Branched transitions API

        public Transition<S, A, C>[] AddBranchedTransition<V>(A action, Func<V> eval, Dictionary<V, Transition<S, A, C>> stateMap) where V : IComparable {
            var transitions = new List<Transition<S, A, C>>();

            foreach (var (k, v) in stateMap) {
                if (v == null) continue;

                v.When((_) =>
                {
                    var res = eval();
                    return res.CompareTo(k) == 0;
                });

                // Register
                AddTransition(action, v);
                transitions.Add(v);
            }

            return [..transitions];
        }

        #endregion

        #region Internal API

        /*
         * ORDER
         * #1: transitions from any state.
         * #2: transitions between defined states.
         * 
         * Each transitions group is sorted. First conditional transitions, then conditionless ones.
         */
        internal List<Transition<S, A, C>> GetSortedActionTransitionsList(StateMachine<S, A, C> machine, A action) {
            List<Transition<S, A, C>> tr = [];

            transitions.TryGetValue(action, out var stateTransitions);
            if (stateTransitions != null)
            {
                tr.AddRange(stateTransitions.OrderByDescending(item => item.IsConditional()));
            }

            if (machine.AnyState().GetTransitions(action)?.Count > 0)
            {
                tr = [.. machine.AnyState().GetTransitions(action)?.OrderByDescending(item => item.IsConditional()), ..tr];
            }

            return tr;
        }

        internal Transition<S, A, C>? GetTransitionByAction(StateMachine<S, A, C> machine, A action, out bool hasCandidates)
        {
            var candidates = GetSortedActionTransitionsList(machine, action);
            hasCandidates = candidates.Count > 0;

            foreach (var transition in candidates)
            {
                if (!transition.IsConditional()) return transition;

                var transitionInfo = new TransitionInfo<S, A, C>
                {
                    Via = action,
                    Machine = machine,
                    ToState = transition.targetState,
                    FromState = machine.CurrentState,
                };
                if (transition.Evaluate(transitionInfo)) return transition;
            }

            return null;
        }

        #endregion
    }
}
