namespace StateNet.States
{
    /// <summary>Represents a named state that can own transitions and lifecycle callbacks.</summary>
    public class State<S, A, C> : AnonymousState<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        /// <summary>Gets the identifier used to register and target this state.</summary>
        public readonly S name; // <- State code (id)
        /// <summary>Creates a state with its identifier and optional initial transitions and callbacks.</summary>
        internal State(S name, Dictionary<A, List<Transition<S, A, C>>>? transitions = null, OnStateEvent? onEnter = null, OnStateEvent? onExit = null) : base(transitions, onEnter, onExit)
        {
            // Store state code
            this.name = name;
        }

        /// <summary>Removes every transition registered for the specified action.</summary>
        public new State<S, A, C> RemoveTransitions(A action)
        {
            base.RemoveTransitions(action);
            return this;
        }

        #region Events API

        /// <summary>Registers a callback that runs after entering this state.</summary>
        public new State<S, A, C> OnEnter(OnStateEvent callback)
        {
            base.OnEnter(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after entering this state.</summary>
        public new State<S, A, C> OnEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnEnter(callback);
            return this;
        }

        /// <summary>Registers a callback that runs after leaving this state.</summary>
        public new State<S, A, C> OnExit(OnStateEvent callback)
        {
            base.OnExit(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs after leaving this state.</summary>
        public new State<S, A, C> OnExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnExit(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before entering this state.</summary>
        public new State<S, A, C> OnBeforeEnter(OnStateEvent callback)
        {
            base.OnBeforeEnter(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before entering this state.</summary>
        public new State<S, A, C> OnBeforeEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnBeforeEnter(callback);
            return this;
        }

        /// <summary>Registers a callback that runs immediately before leaving this state.</summary>
        public new State<S, A, C> OnBeforeExit(OnStateEvent callback)
        {
            base.OnBeforeExit(callback);
            return this;
        }

        /// <summary>Registers an asynchronous callback that runs immediately before leaving this state.</summary>
        public new State<S, A, C> OnBeforeExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.OnBeforeExit(callback);
            return this;
        }

        /// <summary>Removes a callback registered for entry into this state.</summary>
        public new State<S, A, C> RemoveOnEnter(OnStateEvent callback)
        {
            base.RemoveOnEnter(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered for entry into this state.</summary>
        public new State<S, A, C> RemoveOnEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnEnter(callback);
            return this;
        }

        /// <summary>Removes a callback registered for leaving this state.</summary>
        public new State<S, A, C> RemoveOnExit(OnStateEvent callback)
        {
            base.RemoveOnExit(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered for leaving this state.</summary>
        public new State<S, A, C> RemoveOnExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnExit(callback);
            return this;
        }

        /// <summary>Removes a callback registered before entry into this state.</summary>
        public new State<S, A, C> RemoveOnBeforeEnter(OnStateEvent callback)
        {
            base.RemoveOnBeforeEnter(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered before entry into this state.</summary>
        public new State<S, A, C> RemoveOnBeforeEnter(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnBeforeEnter(callback);
            return this;
        }

        /// <summary>Removes a callback registered before leaving this state.</summary>
        public new State<S, A, C> RemoveOnBeforeExit(OnStateEvent callback)
        {
            base.RemoveOnBeforeExit(callback);
            return this;
        }

        /// <summary>Removes an asynchronous callback registered before leaving this state.</summary>
        public new State<S, A, C> RemoveOnBeforeExit(Func<StateNet.Info.TransitionInfo<S, A, C>, Task> callback)
        {
            base.RemoveOnBeforeExit(callback);
            return this;
        }

        #endregion
    }
}
