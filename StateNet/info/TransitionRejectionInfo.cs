namespace StateNet.Info
{
    /// <summary>Explains why an attempted action did not change the machine's state.</summary>
    public enum TransitionRejectionReason
    {
        /// <summary>No transition was registered for the action.</summary>
        NoTransitionForAction,
        /// <summary>Matching transitions existed, but their conditions rejected the action.</summary>
        ConditionsNotMet,
        /// <summary>The selected transition targeted the state the machine already occupied.</summary>
        TargetIsCurrentState,
    }

    /// <summary>Provides the details passed to callbacks when an action is rejected.</summary>
    public readonly struct TransitionRejectionInfo<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        /// <summary>Gets the state in which the action was attempted.</summary>
        public S CurrentState { get; internal init; }
        /// <summary>Gets the rejected action.</summary>
        public A Action { get; internal init; }
        /// <summary>Gets the optional context supplied for this trigger invocation.</summary>
        public object? TriggerContext { get; internal init; }
        /// <summary>Gets the reason the action did not result in a transition.</summary>
        public TransitionRejectionReason Reason { get; internal init; }
        /// <summary>Gets the machine that rejected the action.</summary>
        public StateMachine<S, A, C> Machine { get; internal init; }
    }
}
