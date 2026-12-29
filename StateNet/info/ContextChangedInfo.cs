namespace StateNet.Info
{
    /// <summary>Provides the context values passed to callbacks after a context change.</summary>
    public readonly struct ContextChangedInfo<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        /// <summary>Gets the context value before the change.</summary>
        public C? PreviousContext { get; internal init; }
        /// <summary>Gets the context value after the change.</summary>
        public C? CurrentContext { get; internal init; }
        /// <summary>Gets the machine whose context changed.</summary>
        public StateMachine<S, A, C> Machine { get; internal init; }
    }
}
