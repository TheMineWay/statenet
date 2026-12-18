using StateNet.Info;

namespace StateNet.Tests
{
    public class StateMachineEventsTest
    {
        [Fact]
        public void TransitionAndStateEventsReceiveInfoInExecutionOrder()
        {
            var events = new List<string>();
            object? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                var transition = new Transition<string, string, int>("next", (info) =>
                {
                    AssertTransitionInfo(info);
                    events.Add("transition");
                });
                initial.AddTransition("advance", transition);
                initial.OnExit((info) =>
                {
                    AssertTransitionInfo(info);
                    events.Add("exit");
                });
                next.OnEnter((info) =>
                {
                    AssertTransitionInfo(info);
                    events.Add("enter");
                });
            }, "initial", 42)();

            void AssertTransitionInfo(TransitionInfo<string, string, int> info)
            {
                Assert.Equal("initial", info.FromState);
                Assert.Equal("next", info.ToState);
                Assert.Equal("advance", info.Via);
                Assert.Same(expectedMachine, info.Machine);
            }

            expectedMachine = machine;
            machine.Trigger("advance");

            Assert.Equal(new[] { "transition", "exit", "enter" }, events);
            Assert.Equal("next", machine.CurrentState);
        }

        [Fact]
        public void TriggerWithoutTransitionDoesNotInvokeEvents()
        {
            var eventCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                initial.AddTransition("advance", "next").When((_) => false);
                initial.OnExit((_) => eventCount++);
                builder.AddState("next").OnEnter((_) => eventCount++);
            }, "initial")();

            machine.Trigger("unknown");
            machine.Trigger("advance");

            Assert.Equal("initial", machine.CurrentState);
            Assert.Equal(0, eventCount);
        }
    }
}
