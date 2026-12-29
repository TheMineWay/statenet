namespace StateNet.States
{
    public class State<S, A, C> : AnonymousState<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        public readonly S name; // <- State code (id)
        internal State(S name, Dictionary<A, List<Transition<S, A, C>>>? transitions = null, OnStateEvent? onEnter = null, OnStateEvent? onExit = null) : base(transitions, onEnter, onExit)
        {
            // Store state code
            this.name = name;
        }

        public new State<S, A, C> RemoveTransitions(A action)
        {
            base.RemoveTransitions(action);
            return this;
        }

        #region Events API

        public new State<S, A, C> OnEnter(OnStateEvent callback)
        {
            base.OnEnter(callback);
            return this;
        }

        public new State<S, A, C> OnEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnEnter(callback);
            return this;
        }

        public new State<S, A, C> OnExit(OnStateEvent callback)
        {
            base.OnExit(callback);
            return this;
        }

        public new State<S, A, C> OnExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnExit(callback);
            return this;
        }

        public new State<S, A, C> OnBeforeEnter(OnStateEvent callback)
        {
            base.OnBeforeEnter(callback);
            return this;
        }

        public new State<S, A, C> OnBeforeEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnBeforeEnter(callback);
            return this;
        }

        public new State<S, A, C> OnBeforeExit(OnStateEvent callback)
        {
            base.OnBeforeExit(callback);
            return this;
        }

        public new State<S, A, C> OnBeforeExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnBeforeExit(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnEnter(OnStateEvent callback)
        {
            base.RemoveOnEnter(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnEnter(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnExit(OnStateEvent callback)
        {
            base.RemoveOnExit(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnExit(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnBeforeEnter(OnStateEvent callback)
        {
            base.RemoveOnBeforeEnter(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnBeforeEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnBeforeEnter(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnBeforeExit(OnStateEvent callback)
        {
            base.RemoveOnBeforeExit(callback);
            return this;
        }

        public new State<S, A, C> RemoveOnBeforeExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnBeforeExit(callback);
            return this;
        }

        #endregion
    }
}
