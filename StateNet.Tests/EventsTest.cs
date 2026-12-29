using StateNet.Info;

namespace StateNet.Tests
{
    public class EventsTest
    {
        [Fact]
        public void TransitionCallbackUsesConstructorRegistration()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++));
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(1, callbackCount);
            Assert.Equal("next", machine.CurrentState);
        }

        [Fact]
        public void StateCallbacksRunInRegistrationOrder()
        {
            var events = new List<string>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");

                initial.OnExit((_) => events.Add("exit-1"))
                    .OnExit((_) => events.Add("exit-2"));
                next.OnEnter((_) => events.Add("enter-1"))
                    .OnEnter((_) => events.Add("enter-2"));
                initial.AddTransition("advance", next);
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(["exit-1", "exit-2", "enter-1", "enter-2"], events);
        }

        [Fact]
        public void BeforeAndAfterStateCallbacksRunInLifecycleOrder()
        {
            var events = new List<string>();
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");

                initial.OnBeforeExit((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("initial", info.Machine.CurrentState);
                    events.Add("before-exit");
                });
                next.OnBeforeEnter((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("initial", info.Machine.CurrentState);
                    events.Add("before-enter");
                });
                initial.AddTransition("advance", new Transition<string, string, int>("next", (info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("transition");
                }));
                initial.OnExit((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("exit");
                });
                next.OnEnter((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("enter");
                });
            }, "initial")();
            expectedMachine = machine;

            void AssertTransitionInfo(TransitionInfo<string, string, int> info)
            {
                Assert.Equal("initial", info.FromState);
                Assert.Equal("next", info.ToState);
                Assert.Equal("advance", info.Via);
                Assert.Same(expectedMachine, info.Machine);
            }

            machine.Trigger("advance");

            Assert.Equal(["before-exit", "before-enter", "transition", "exit", "enter"], events);
            Assert.Equal("next", machine.CurrentState);
        }

        [Fact]
        public void ExceptionFromBeforeCallbackAbortsTransition()
        {
            var transitionCallbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.OnBeforeExit((_) => throw new InvalidOperationException("before-exit failed"));
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => transitionCallbackCount++));
            }, "initial")();

            var exception = Assert.Throws<InvalidOperationException>(() => machine.Trigger("advance"));

            Assert.Equal("before-exit failed", exception.Message);
            Assert.Equal("initial", machine.CurrentState);
            Assert.Equal(0, transitionCallbackCount);
        }

        [Fact]
        public void TransitionCallbackReceivesCurrentMachineAndContext()
        {
            TransitionInfo<string, string, int>? received = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (info) => received = info));
            }, "initial", 42)();

            machine.Trigger("advance");

            Assert.NotNull(received);
            Assert.Same(machine, received.Value.Machine);
            Assert.Equal("initial", received.Value.FromState);
            Assert.Equal("next", received.Value.ToState);
            Assert.Equal("advance", received.Value.Via);
            Assert.Equal(42, machine.Context);
        }

        [Fact]
        public void AnyStateTransitionCallbackRunsFromAnyDefinedState()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.AddState("initial");
                builder.AddState("first");
                builder.AddState("reset");

                builder.AnyState().AddTransition("go", "first");
                builder.AnyState().AddTransition("reset", new Transition<string, string, int>("initial", (_) => callbackCount++));
            }, "initial")();

            machine.Trigger("go");
            machine.Trigger("reset");

            Assert.Equal(1, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void BranchedTransitionInvokesOnlySelectedBranchCallback()
        {
            var selected = "green";
            var invocations = new List<string>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("green");
                builder.AddState("red");

                var branches = new Dictionary<string, Transition<string, string, int>>
                {
                    ["green"] = new("green", (_) => invocations.Add("green")),
                    ["red"] = new("red", (_) => invocations.Add("red")),
                };
                initial.AddBranchedTransition("change", () => selected, branches);
            }, "initial")();

            machine.Trigger("change");

            Assert.Equal(["green"], invocations);
            Assert.Equal("green", machine.CurrentState);
        }

        [Fact]
        public void ConditionalEventCallbackIsNotInvokedWhenTransitionIsRejected()
        {
            var callbackCount = 0;
            var conditionCount = 0;
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++))
                    .When((info) =>
                    {
                        conditionCount++;
                        Assert.Equal("initial", info.FromState);
                        Assert.Equal("next", info.ToState);
                        Assert.Equal("advance", info.Via);
                        Assert.Same(expectedMachine, info.Machine);
                        return false;
                    });
            }, "initial")();

            expectedMachine = machine;
            machine.Trigger("advance");

            Assert.Equal(1, conditionCount);
            Assert.Equal(0, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void RemovedTransitionDoesNotInvokeEvents()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++))
                    .When((_) => true);
                initial.OnExit((_) => callbackCount++);
                builder.AddState("next").OnEnter((_) => callbackCount++);
                initial.RemoveTransitions("advance");
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(0, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void TransitionToSelfDoesNotInvokeAnyEvents()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                initial.AddTransition("loop", new Transition<string, string, int>("initial", (_) => callbackCount++));
                initial.OnExit((_) => callbackCount++);
                initial.OnEnter((_) => callbackCount++);
            }, "initial")();

            machine.Trigger("loop");

            Assert.Equal(0, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void UnknownActionDoesNotInvokeStateOrTransitionEvents()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++));
                initial.OnExit((_) => callbackCount++);
                next.OnEnter((_) => callbackCount++);
            }, "initial")();

            machine.Trigger("unknown");

            Assert.Equal(0, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }
    }
}