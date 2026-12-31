namespace StateNet.Tests
{
    public class StateEventSubscriptionTest
    {
        [Fact]
        public void StateEventCanBeAddedAfterOperationToOnlyOneMachine()
        {
            var blueprint = CreateBlueprint((_) => { });
            var firstMachine = blueprint();
            var secondMachine = blueprint();
            var callbackCount = 0;
            StateNet.States.AnonymousState<string, string, int>.OnStateEvent callback = info =>
            {
                Assert.Equal("initial", info.FromState);
                Assert.Equal("active", info.ToState);
                Assert.Equal("activate", info.Via);
                callbackCount++;
            };

            firstMachine.Trigger("activate");
            firstMachine.OnEnter("active", callback);
            firstMachine.Trigger("deactivate");
            firstMachine.Trigger("activate");
            secondMachine.Trigger("activate");

            Assert.Equal(1, callbackCount);
            Assert.Throws<KeyNotFoundException>(() => firstMachine.OnEnter("missing", callback));
        }

        [Fact]
        public void AllStateLifecycleEventsCanBeAddedByStateIdentifier()
        {
            var events = new List<string>();
            var machine = CreateBlueprint((_) => { })();

            machine.OnBeforeExit("initial", (_) => events.Add("before-exit"));
            machine.OnBeforeEnter("active", (_) => events.Add("before-enter"));
            machine.OnExit("initial", (_) => events.Add("exit"));
            machine.OnEnter("active", (_) => events.Add("enter"));

            machine.Trigger("activate");

            Assert.Equal(["before-exit", "before-enter", "exit", "enter"], events);
        }

        [Theory]
        [InlineData(StateEventType.BeforeEnter)]
        [InlineData(StateEventType.BeforeExit)]
        [InlineData(StateEventType.Enter)]
        [InlineData(StateEventType.Exit)]
        public void RemovingStateEventFromOneMachinePreservesItOnItsBlueprintSibling(StateEventType eventToRemove)
        {
            var beforeEnterCount = 0;
            var beforeExitCount = 0;
            var enterCount = 0;
            var exitCount = 0;
            StateNet.States.AnonymousState<string, string, int>.OnStateEvent beforeEnter = (_) => beforeEnterCount++;
            StateNet.States.AnonymousState<string, string, int>.OnStateEvent beforeExit = (_) => beforeExitCount++;
            StateNet.States.AnonymousState<string, string, int>.OnStateEvent enter = (_) => enterCount++;
            StateNet.States.AnonymousState<string, string, int>.OnStateEvent exit = (_) => exitCount++;
            var blueprint = CreateBlueprint((active) =>
            {
                active.OnBeforeEnter(beforeEnter);
                active.OnBeforeExit(beforeExit);
                active.OnEnter(enter);
                active.OnExit(exit);
            });
            var firstMachine = blueprint();
            var secondMachine = blueprint();

            firstMachine.Trigger("activate");
            firstMachine.Trigger("deactivate");
            beforeEnterCount = 0;
            beforeExitCount = 0;
            enterCount = 0;
            exitCount = 0;

            switch (eventToRemove)
            {
                case StateEventType.BeforeEnter:
                    firstMachine.RemoveOnBeforeEnter("active", beforeEnter);
                    break;
                case StateEventType.BeforeExit:
                    firstMachine.RemoveOnBeforeExit("active", beforeExit);
                    break;
                case StateEventType.Enter:
                    firstMachine.RemoveOnEnter("active", enter);
                    break;
                case StateEventType.Exit:
                    firstMachine.RemoveOnExit("active", exit);
                    break;
            }

            firstMachine.Trigger("activate");
            firstMachine.Trigger("deactivate");
            secondMachine.Trigger("activate");
            secondMachine.Trigger("deactivate");

            Assert.Equal(eventToRemove == StateEventType.BeforeEnter ? 1 : 2, beforeEnterCount);
            Assert.Equal(eventToRemove == StateEventType.BeforeExit ? 1 : 2, beforeExitCount);
            Assert.Equal(eventToRemove == StateEventType.Enter ? 1 : 2, enterCount);
            Assert.Equal(eventToRemove == StateEventType.Exit ? 1 : 2, exitCount);
        }

        private static Func<StateMachine<string, string, int>> CreateBlueprint(Action<StateNet.States.State<string, string, int>> configureActive)
        {
            return StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var active = builder.AddState("active");
                initial.AddTransition("activate", active);
                active.AddTransition("deactivate", initial);
                configureActive(active);
            }, "initial");
        }

        public enum StateEventType
        {
            BeforeEnter,
            BeforeExit,
            Enter,
            Exit,
        }
    }
}
