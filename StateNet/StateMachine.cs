using StateNet.Info;
using StateNet.States;

namespace StateNet
{
    /// <summary>Runs transitions between states and exposes machine-wide lifecycle events.</summary>
    public class StateMachine<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        #region Factory
        /// <summary>Creates a machine with its initial state and context.</summary>
        internal StateMachine(S initialState, C? initialContext) {
            CurrentState = initialState;
            Context = initialContext;
        }

        /// <summary>Builds a reusable factory that configures a machine before it is initialized.</summary>
        public static Func<StateMachine<S, A, C>> Factory(Action<MutableStateMachine<S, A, C>> builder, S initialState, C? initialContext = default) => () =>
        {
            var machine = new MutableStateMachine<S, A, C>(initialState, initialContext);
            builder(machine);
            machine.InvokeOnInitialized();
            return machine;
        };

        #endregion

        #region Events

        private readonly CallbackList<TransitionInfo<S, A, C>> TransitionCompletedEvent = new();
        private readonly CallbackList<TransitionRejectionInfo<S, A, C>> TransitionRejectedEvent = new();
        private readonly CallbackList<ContextChangedInfo<S, A, C>> ContextChangedEvent = new();
        private readonly CallbackList<StateMachine<S, A, C>> InitializedEvent = new();
        private bool isInitialized;

        /// <summary>Marks construction complete and notifies registered initialization callbacks.</summary>
        internal void InvokeOnInitialized()
        {
            isInitialized = true;
            InitializedEvent.Invoke(this);
        }

        #endregion

        #region API

        /// <summary>Attempts the first eligible transition for an action without additional trigger context.</summary>
        public void Trigger(A action)
        {
            Trigger(action, null);
        }

        /// <summary>Attempts the first eligible transition and exposes its trigger context to callbacks.</summary>
        public void Trigger(A action, object? triggerContext)
        {
            states.TryGetValue(CurrentState, out var oldState);

            // If current state is not defined, temporarily create a simulated state instance
            oldState ??= new(CurrentState);
            var oldStateName = CurrentState;

            // Get the first valid transition
            var transition = oldState.GetTransitionByAction(this, action, triggerContext, out var hasCandidates);
            if (transition == null)
            {
                var rejectionInfo = new TransitionRejectionInfo<S, A, C>
                {
                    CurrentState = oldStateName,
                    Action = action,
                    TriggerContext = triggerContext,
                    Reason = hasCandidates
                        ? TransitionRejectionReason.ConditionsNotMet
                        : TransitionRejectionReason.NoTransitionForAction,
                    Machine = this,
                };
                TransitionRejectedEvent.Invoke(rejectionInfo);
                return;
            }

            // Disable transitions to itself
            // TODO: this might be configurable in the future
            if (CurrentState.Equals(transition.targetState))
            {
                TransitionRejectedEvent.Invoke(new TransitionRejectionInfo<S, A, C>
                {
                    CurrentState = oldStateName,
                    Action = action,
                    TriggerContext = triggerContext,
                    Reason = TransitionRejectionReason.TargetIsCurrentState,
                    Machine = this,
                });
                return;
            }

            // Get transition info
            TransitionInfo<S, A, C> transitionInfo = new()
            {
                FromState = oldStateName,
                ToState = transition.targetState,
                Via = action,
                Machine = this,
                TriggerContext = triggerContext,
            };

            var current = states[transition.targetState];
            oldState.InvokeBeforeExit(transitionInfo);
            current.InvokeBeforeEnter(transitionInfo);

            CurrentState = transition.targetState; // Change current state

            // Trigger transition with context info (action and machine)
            transition.Transitate(transitionInfo);

            // Invoke state events
            oldState.InvokeOnExit(transitionInfo);
            current.InvokeOnEnter(transitionInfo);

            // Machine events
            TransitionCompletedEvent.Invoke(transitionInfo);
        }

        /// <summary>Replaces the context and notifies listeners only when its value changes.</summary>
        public void SetContext(C context) {
            var previousContext = Context;
            if (EqualityComparer<C?>.Default.Equals(previousContext, context)) return;

            Context = context;
            ContextChangedEvent.Invoke(new ContextChangedInfo<S, A, C>
            {
                PreviousContext = previousContext,
                CurrentContext = context,
                Machine = this,
            });
        }

        /// <summary>Sets the current state directly without running transition or lifecycle callbacks.</summary>
        public void SetState(S state)
        {
            CurrentState = state;
        }

        /// <summary>Updates the context from its current value and returns the resulting value.</summary>
        public C MutateContext(Func<C, C> mutateFn)
        {
            SetContext(mutateFn(Context!));
            return Context!;
        }

        // From any state
        /// <summary>Gets the shared state used to register transitions available from any state.</summary>
        public AnonymousState<S, A, C> AnyState() => anyState;

        #endregion

        #region Events API

        /// <summary>Registers a callback for transitions that complete successfully.</summary>
        public StateMachine<S, A, C> OnTransitionCompleted(Transition<S, A, C>.OnTransitionEvent callback)
        {
            TransitionCompletedEvent.Add(callback, callback.Invoke);
            return this;
        }

        /// <summary>Registers an asynchronous callback for transitions that complete successfully.</summary>
        public StateMachine<S, A, C> OnTransitionCompleted(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            TransitionCompletedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback for actions that do not produce a transition.</summary>
        public StateMachine<S, A, C> OnTransitionRejected(Action<TransitionRejectionInfo<S, A, C>> callback)
        {
            TransitionRejectedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback for actions that do not produce a transition.</summary>
        public StateMachine<S, A, C> OnTransitionRejected(Func<TransitionRejectionInfo<S, A, C>, Task> callback)
        {
            TransitionRejectedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback for context changes.</summary>
        public StateMachine<S, A, C> OnContextChanged(Action<ContextChangedInfo<S, A, C>> callback)
        {
            ContextChangedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback for context changes.</summary>
        public StateMachine<S, A, C> OnContextChanged(Func<ContextChangedInfo<S, A, C>, Task> callback)
        {
            ContextChangedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback for machine initialization, or invokes it immediately if already initialized.</summary>
        public StateMachine<S, A, C> OnInitialized(Action<StateMachine<S, A, C>> callback)
        {
            if (isInitialized)
                CallbackRunner.Invoke(() => callback(this));
            else
                InitializedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback for machine initialization, or invokes it immediately if already initialized.</summary>
        public StateMachine<S, A, C> OnInitialized(Func<StateMachine<S, A, C>, Task> callback)
        {
            if (isInitialized)
                CallbackRunner.Invoke(() => callback(this));
            else
                InitializedEvent.Add(callback);
            return this;
        }

        /// <summary>Registers a callback that runs after entering the named state.</summary>
        public StateMachine<S, A, C> OnEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnEnter(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after entering the named state.</summary>
        public StateMachine<S, A, C> OnEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnEnter(callback);
            return this;
        }

        /// <summary>Registers a callback that runs after leaving the named state.</summary>
        public StateMachine<S, A, C> OnExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnExit(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after leaving the named state.</summary>
        public StateMachine<S, A, C> OnExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnExit(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before entering the named state.</summary>
        public StateMachine<S, A, C> OnBeforeEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnBeforeEnter(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before entering the named state.</summary>
        public StateMachine<S, A, C> OnBeforeEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnBeforeEnter(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before leaving the named state.</summary>
        public StateMachine<S, A, C> OnBeforeExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnBeforeExit(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before leaving the named state.</summary>
        public StateMachine<S, A, C> OnBeforeExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnBeforeExit(callback);
            return this;
        }

        /// <summary>Removes a previously registered callback that runs after entering the named state.</summary>
        public StateMachine<S, A, C> RemoveOnEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnEnter(callback);
            return this;
        }

        /// <summary>Removes a previously registered asynchronous callback that runs after entering the named state.</summary>
        public StateMachine<S, A, C> RemoveOnEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnEnter(callback);
            return this;
        }

        /// <summary>Removes a previously registered callback that runs after leaving the named state.</summary>
        public StateMachine<S, A, C> RemoveOnExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnExit(callback);
            return this;
        }

        /// <summary>Removes a previously registered asynchronous callback that runs after leaving the named state.</summary>
        public StateMachine<S, A, C> RemoveOnExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnExit(callback);
            return this;
        }

        /// <summary>Removes a previously registered callback that runs before entering the named state.</summary>
        public StateMachine<S, A, C> RemoveOnBeforeEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnBeforeEnter(callback);
            return this;
        }

        /// <summary>Removes a previously registered asynchronous callback that runs before entering the named state.</summary>
        public StateMachine<S, A, C> RemoveOnBeforeEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnBeforeEnter(callback);
            return this;
        }

        /// <summary>Removes a previously registered callback that runs before leaving the named state.</summary>
        public StateMachine<S, A, C> RemoveOnBeforeExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnBeforeExit(callback);
            return this;
        }

        /// <summary>Removes a previously registered asynchronous callback that runs before leaving the named state.</summary>
        public StateMachine<S, A, C> RemoveOnBeforeExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnBeforeExit(callback);
            return this;
        }

        #endregion

        #region Info API

        /// <summary>Returns the identifiers of states currently registered with the machine.</summary>
        public S[] GetStates() => [.. states.Keys];

        /// <summary>Gets the state the machine currently occupies.</summary>
        public S CurrentState { get; protected set; }
        /// <summary>Stores the registered states used to resolve transition destinations.</summary>
        readonly protected Dictionary<S, State<S, A, C>> states = [];

        /// <summary>Gets the context currently associated with the machine.</summary>
        public C? Context { get; protected set; }

        /// <summary>Stores transitions and callbacks that apply from every state.</summary>
        protected readonly AnonymousState<S, A, C> anyState = new();

        #endregion
    }
}
