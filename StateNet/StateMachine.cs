using StateNet.Info;
using StateNet.States;

namespace StateNet
{
    public class StateMachine<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        #region Factory
        internal StateMachine(S initialState, C? initialContext) {
            CurrentState = initialState;
            Context = initialContext;
        }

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

        internal void InvokeOnInitialized()
        {
            isInitialized = true;
            InitializedEvent.Invoke(this);
        }

        #endregion

        #region API

        public void Trigger(A action)
        {
            states.TryGetValue(CurrentState, out var oldState);

            // If current state is not defined, temporarily create a simulated state instance
            oldState ??= new(CurrentState);
            var oldStateName = CurrentState;

            // Get the first valid transition
            var transition = oldState.GetTransitionByAction(this, action, out var hasCandidates);
            if (transition == null)
            {
                var rejectionInfo = new TransitionRejectionInfo<S, A, C>
                {
                    CurrentState = oldStateName,
                    Action = action,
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
                    Reason = TransitionRejectionReason.TargetIsCurrentState,
                    Machine = this,
                });
                return;
            }

            // Get transition info
            TransitionInfo<S, A, C> transitionInfo = new() { FromState = oldStateName, ToState = transition.targetState, Via = action, Machine = this };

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

        public void SetState(S state)
        {
            CurrentState = state;
        }

        public C MutateContext(Func<C, C> mutateFn)
        {
            SetContext(mutateFn(Context!));
            return Context!;
        }

        // From any state
        public AnonymousState<S, A, C> AnyState() => anyState;

        #endregion

        #region Events API

        public StateMachine<S, A, C> OnTransitionCompleted(Transition<S, A, C>.OnTransitionEvent callback)
        {
            TransitionCompletedEvent.Add(callback, callback.Invoke);
            return this;
        }

        public StateMachine<S, A, C> OnTransitionCompleted(Func<TransitionInfo<S, A, C>, Task> callback)
        {
            TransitionCompletedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnTransitionRejected(Action<TransitionRejectionInfo<S, A, C>> callback)
        {
            TransitionRejectedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnTransitionRejected(Func<TransitionRejectionInfo<S, A, C>, Task> callback)
        {
            TransitionRejectedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnContextChanged(Action<ContextChangedInfo<S, A, C>> callback)
        {
            ContextChangedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnContextChanged(Func<ContextChangedInfo<S, A, C>, Task> callback)
        {
            ContextChangedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnInitialized(Action<StateMachine<S, A, C>> callback)
        {
            if (isInitialized)
                CallbackRunner.Invoke(() => callback(this));
            else
                InitializedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnInitialized(Func<StateMachine<S, A, C>, Task> callback)
        {
            if (isInitialized)
                CallbackRunner.Invoke(() => callback(this));
            else
                InitializedEvent.Add(callback);
            return this;
        }

        public StateMachine<S, A, C> OnEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> OnEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> OnExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnExit(callback);
            return this;
        }

        public StateMachine<S, A, C> OnExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnExit(callback);
            return this;
        }

        public StateMachine<S, A, C> OnBeforeEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnBeforeEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> OnBeforeEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnBeforeEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> OnBeforeExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].OnBeforeExit(callback);
            return this;
        }

        public StateMachine<S, A, C> OnBeforeExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].OnBeforeExit(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnExit(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnExit(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnBeforeEnter(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnBeforeEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnBeforeEnter(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnBeforeEnter(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnBeforeExit(S stateName, AnonymousState<S, A, C>.OnStateEvent callback)
        {
            states[stateName].RemoveOnBeforeExit(callback);
            return this;
        }

        public StateMachine<S, A, C> RemoveOnBeforeExit(S stateName, Func<TransitionInfo<S, A, C>, Task> callback)
        {
            states[stateName].RemoveOnBeforeExit(callback);
            return this;
        }

        #endregion

        #region Info API

        public S[] GetStates() => [.. states.Keys];

        public S CurrentState { get; protected set; }
        readonly protected Dictionary<S, State<S, A, C>> states = [];

        public C? Context { get; protected set; }

        protected readonly AnonymousState<S, A, C> anyState = new();

        #endregion
    }
}
