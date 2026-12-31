using StateNet.Info;

namespace StateNet.States
{
    /// <summary>Defines reusable transitions and lifecycle callbacks without requiring a registered state.</summary>
    public class AnonymousState<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {

        /// <summary>Handles a state lifecycle event using transition details.</summary>
        public delegate void OnStateEvent(TransitionInfo<S, A, C> transitionInfo);

        private readonly Dictionary<A, List<Transition<S, A, C>>> transitions = [];
        /// <summary>Creates a state-like transition source and optionally attaches its initial callbacks.</summary>
        internal AnonymousState(Dictionary<A, List<Transition<S, A, C>>>? transitions = null, OnStateEvent? onEnter = null, OnStateEvent? onExit = null, OnStateEvent? onBeforeEnter = null, OnStateEvent? onBeforeExit = null)
        {
            if (transitions != null) this.transitions = transitions;

            // Register default events
            if (onEnter != null) OnEnterEvent.Add(onEnter, onEnter.Invoke);
            if (onExit != null) OnExitEvent.Add(onExit, onExit.Invoke);
            if (onBeforeEnter != null) BeforeEnterEvent.Add(onBeforeEnter, onBeforeEnter.Invoke);
            if (onBeforeExit != null) BeforeExitEvent.Add(onBeforeExit, onBeforeExit.Invoke);
        }

        #region Events

        private readonly CallbackList<TransitionInfo<S, A, C>> OnEnterEvent = new();
        /// <summary>Runs callbacks registered for entering this state-like source.</summary>
        internal void InvokeOnEnter(TransitionInfo<S, A, C> transitionInfo) => OnEnterEvent.Invoke(transitionInfo);

        private readonly CallbackList<TransitionInfo<S, A, C>> OnExitEvent = new();
        /// <summary>Runs callbacks registered for leaving this state-like source.</summary>
        internal void InvokeOnExit(TransitionInfo<S, A, C> transitionInfo) => OnExitEvent.Invoke(transitionInfo);

        private readonly CallbackList<TransitionInfo<S, A, C>> BeforeEnterEvent = new();
        /// <summary>Runs callbacks registered before entering this state-like source.</summary>
        internal void InvokeBeforeEnter(TransitionInfo<S, A, C> transitionInfo) => BeforeEnterEvent.Invoke(transitionInfo);

        private readonly CallbackList<TransitionInfo<S, A, C>> BeforeExitEvent = new();
        /// <summary>Runs callbacks registered before leaving this state-like source.</summary>
        internal void InvokeBeforeExit(TransitionInfo<S, A, C> transitionInfo) => BeforeExitEvent.Invoke(transitionInfo);

        #endregion

        #region Transitions API

        /// <summary>Adds a transition for an action and optionally runs a callback when it is taken.</summary>
        public Transition<S, A, C> AddTransition(A action, State<S, A, C> targetState, Transition<S, A, C>.OnTransitionEvent? onTransition = null) =>
            AddTransition(action, new Transition<S, A, C>(targetState, onTransition));

        /// <summary>Adds a transition for an action with an asynchronous callback when it is taken.</summary>
        public Transition<S, A, C> AddTransition(A action, State<S, A, C> targetState, Func<TransitionInfo<S, A, C>, Task> onTransition) =>
            AddTransition(action, new Transition<S, A, C>(targetState, onTransition));

        /// <summary>Adds a transition by target identifier and optionally runs a callback when it is taken.</summary>
        public Transition<S, A, C> AddTransition(A action, S targetStateName, Transition<S, A, C>.OnTransitionEvent? onTransition = null) =>
            AddTransition(action, new Transition<S, A, C>(targetStateName, onTransition));

        /// <summary>Adds a transition by target identifier with an asynchronous callback when it is taken.</summary>
        public Transition<S, A, C> AddTransition(A action, S targetStateName, Func<TransitionInfo<S, A, C>, Task> onTransition) =>
            AddTransition(action, new Transition<S, A, C>(targetStateName, onTransition));

        /// <summary>Registers an existing transition for an action and returns it for further configuration.</summary>
        public Transition<S, A, C> AddTransition(A action, Transition<S, A, C> transition)
        {
            if (!transitions.ContainsKey(action)) transitions[action] = [];
            transitions[action].Add(transition);
            return transition;
        }

        /// <summary>Removes every transition registered for the specified action.</summary>
        public AnonymousState<S, A, C> RemoveTransitions(A action)
        {
            transitions.Remove(action);
            return this;
        }

        /// <summary>Gets the transitions registered for an action, or <see langword="null"/> when none exist.</summary>
        public List<Transition<S, A, C>>? GetTransitions(A action) {
            transitions.TryGetValue(action, out List<Transition<S, A, C>>? value);
            return value;
        }

        #endregion

        #region Events API

        /// <summary>Registers a callback that runs after entering this state.</summary>
        public AnonymousState<S, A, C> OnEnter(OnStateEvent callback)
        {
            OnEnterEvent.Add(callback, callback.Invoke);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after entering this state.</summary>
        public AnonymousState<S, A, C> OnEnter(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            OnEnterEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback that runs after leaving this state.</summary>
        public AnonymousState<S, A, C> OnExit(OnStateEvent callback)
        {
            OnExitEvent.Add(callback, callback.Invoke);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after leaving this state.</summary>
        public AnonymousState<S, A, C> OnExit(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            OnExitEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before entering this state.</summary>
        public AnonymousState<S, A, C> OnBeforeEnter(OnStateEvent callback)
        {
            BeforeEnterEvent.Add(callback, callback.Invoke);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before entering this state.</summary>
        public AnonymousState<S, A, C> OnBeforeEnter(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            BeforeEnterEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before leaving this state.</summary>
        public AnonymousState<S, A, C> OnBeforeExit(OnStateEvent callback)
        {
            BeforeExitEvent.Add(callback, callback.Invoke);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before leaving this state.</summary>
        public AnonymousState<S, A, C> OnBeforeExit(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            BeforeExitEvent.Add(callback);
            return this;
        }

        /// <summary>Removes a callback registered for entry into this state.</summary>
        public AnonymousState<S, A, C> RemoveOnEnter(OnStateEvent callback)
        {
            OnEnterEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered for entry into this state.</summary>
        public AnonymousState<S, A, C> RemoveOnEnter(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            OnEnterEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes a callback registered for leaving this state.</summary>
        public AnonymousState<S, A, C> RemoveOnExit(OnStateEvent callback)
        {
            OnExitEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered for leaving this state.</summary>
        public AnonymousState<S, A, C> RemoveOnExit(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            OnExitEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes a callback registered before entry into this state.</summary>
        public AnonymousState<S, A, C> RemoveOnBeforeEnter(OnStateEvent callback)
        {
            BeforeEnterEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered before entry into this state.</summary>
        public AnonymousState<S, A, C> RemoveOnBeforeEnter(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            BeforeEnterEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes a callback registered before leaving this state.</summary>
        public AnonymousState<S, A, C> RemoveOnBeforeExit(OnStateEvent callback)
        {
            BeforeExitEvent.Remove(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered before leaving this state.</summary>
        public AnonymousState<S, A, C> RemoveOnBeforeExit(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            BeforeExitEvent.Remove(callback);
            return this;
        }

        #endregion

        #region Branched transitions API

        /// <summary>Registers mutually selected transitions for an action using the evaluated value as the branch key.</summary>
        public Transition<S, A, C>[] AddBranchedTransition<V>(A action, Func<V> eval, Dictionary<V, Transition<S, A, C>> stateMap) where V : IComparable {
            var transitions = new List<Transition<S, A, C>>();
            var branchGroup = new object();

            foreach (var (k, v) in stateMap) {
                if (v == null) continue;

                v.When((_, evaluationCache) =>
                {
                    var res = evaluationCache.GetOrEvaluate(branchGroup, eval);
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
        /// <summary>Collects matching transitions with machine-wide choices ordered before state-local choices.</summary>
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

        /// <summary>Selects the first transition whose conditions accept the action.</summary>
        internal Transition<S, A, C>? GetTransitionByAction(StateMachine<S, A, C> machine, A action, object? triggerContext, out bool hasCandidates)
        {
            var candidates = GetSortedActionTransitionsList(machine, action);
            var evaluationCache = new TransitionEvaluationCache();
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
                    TriggerContext = triggerContext,
                };
                if (transition.Evaluate(transitionInfo, evaluationCache)) return transition;
            }

            return null;
        }

        #endregion
    }
}
