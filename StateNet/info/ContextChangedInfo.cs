namespace StateNet.Info
{
    public readonly struct ContextChangedInfo<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        public C? PreviousContext { get; internal init; }
        public C? CurrentContext { get; internal init; }
        public StateMachine<S, A, C> Machine { get; internal init; }
    }
}
