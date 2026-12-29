namespace StateNet.Info
{
    public enum TransitionRejectionReason
    {
        NoTransitionForAction,
        ConditionsNotMet,
        TargetIsCurrentState,
    }

    public readonly struct TransitionRejectionInfo<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        public S CurrentState { get; internal init; }
        public A Action { get; internal init; }
        public TransitionRejectionReason Reason { get; internal init; }
        public StateMachine<S, A, C> Machine { get; internal init; }
    }
}
