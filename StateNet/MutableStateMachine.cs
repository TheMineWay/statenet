using StateNet.States;

namespace StateNet
{
    /// <summary>Builds or modifies the states registered with a state machine.</summary>
    public class MutableStateMachine<S, A, C> : StateMachine<S, A, C> where S : notnull, IComparable where A : notnull, IComparable
    {
        #region Factory
        /// <summary>Creates a mutable machine with its initial state and context.</summary>
        internal MutableStateMachine(S initialState, C? initialContext) : base(initialState, initialContext) {}

        /// <summary>Builds a reusable factory that configures a mutable machine before initialization.</summary>
        public static new Func<MutableStateMachine<S, A, C>> Factory(Action<MutableStateMachine<S, A, C>> builder, S initialState, C? initialContext = default) => () =>
        {
            var machine = new MutableStateMachine<S, A, C>(initialState, initialContext);
            builder(machine);
            machine.InvokeOnInitialized();
            return machine;
        };

        #endregion

        #region API.Build
        /// <summary>Registers a state or replaces the existing state with the same identifier.</summary>
        public State<S, A, C> AddState(S stateName, Dictionary<A, List<Transition<S, A, C>>>? transitions = null)
        {
            var state = new State<S, A, C>(stateName, transitions);
            states[stateName] = state;
            return state;
        }

        /// <summary>Removes the state with the specified identifier.</summary>
        public void RemoveState(S stateName) => states.Remove(stateName);

        #endregion
    }
}
