namespace StateNet.Info
{
    /// <summary>Provides the details passed to callbacks for a selected transition.</summary>
    public struct TransitionInfo<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        /// <summary>Gets the state the machine leaves.</summary>
        public S FromState { get; internal set; }
        /// <summary>Gets the state the machine enters.</summary>
        public S ToState { get; internal set; }
        /// <summary>Gets the action that selected the transition.</summary>
        public A Via { get; internal set; }
        /// <summary>Gets the machine performing the transition.</summary>
        public StateMachine<S, A, C> Machine { get; internal set; }
        /// <summary>Gets the optional context supplied for this trigger invocation.</summary>
        public object? TriggerContext { get; internal set; }
    }
}
