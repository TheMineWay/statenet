using StateNet.Info;

namespace StateNet.Tests
{
    public class StateLifecycleEventsTest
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
        public void AddTransitionCallbackWorksWithStateAndNameTargets()
        {
            var events = new List<string>();
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                builder.AddState("final");

                initial.AddTransition("advance", next, (info) =>
                {
                    AssertTransitionInfo(info, "initial", "next", "advance");
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("advance");
                });
                next.AddTransition("finish", "final", (info) =>
                {
                    AssertTransitionInfo(info, "next", "final", "finish");
                    Assert.Equal("final", info.Machine.CurrentState);
                    events.Add("finish");
                });
            }, "initial")();
            expectedMachine = machine;

            void AssertTransitionInfo(TransitionInfo<string, string, int> info, string from, string to, string action)
            {
                Assert.Equal(from, info.FromState);
                Assert.Equal(to, info.ToState);
                Assert.Equal(action, info.Via);
                Assert.Same(expectedMachine, info.Machine);
            }

            machine.Trigger("advance");
            machine.Trigger("finish");

            Assert.Equal(["advance", "finish"], events);
            Assert.Equal("final", machine.CurrentState);
        }

        [Fact]
        public void AddTransitionCallbackRunsOnlyForSelectedConditionalTransition()
        {
            var callbacks = new List<string>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var rejected = builder.AddState("rejected");
                var selected = builder.AddState("selected");

                initial.AddTransition("choose", rejected, (_) => callbacks.Add("rejected"))
                    .When((_) => false);
                initial.AddTransition("choose", selected, (_) => callbacks.Add("selected"));
            }, "initial")();

            machine.Trigger("choose");

            Assert.Equal(["selected"], callbacks);
            Assert.Equal("selected", machine.CurrentState);
        }

        [Fact]
        public void StateCallbacksRunInRegistrationOrder()
        {
            var events = new List<string>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");

                initial.OnBeforeExit((_) => events.Add("before-exit-1"))
                    .OnBeforeExit((_) => events.Add("before-exit-2"));
                next.OnBeforeEnter((_) => events.Add("before-enter-1"))
                    .OnBeforeEnter((_) => events.Add("before-enter-2"));
                initial.OnExit((_) => events.Add("exit-1"))
                    .OnExit((_) => events.Add("exit-2"));
                next.OnEnter((_) => events.Add("enter-1"))
                    .OnEnter((_) => events.Add("enter-2"));
                initial.AddTransition("advance", next);
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(
                [
                    "before-exit-1", "before-exit-2",
                    "before-enter-1", "before-enter-2",
                    "exit-1", "exit-2",
                    "enter-1", "enter-2",
                ],
                events);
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
        public void CallbackFailureDoesNotAbortTransitionOrLaterCallbacks()
        {
            var callbackCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                initial.OnBeforeExit((_) => throw new InvalidOperationException("before-exit failed"));
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++));
                next.OnEnter((_) => callbackCount++);
                builder.OnTransitionCompleted((_) => callbackCount++);
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal("next", machine.CurrentState);
            Assert.Equal(3, callbackCount);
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
        public void TriggerContextIsAvailableToConditionsAndSuccessfulTransitionCallbacksOnlyForThatTrigger()
        {
            var triggerContext = new object();
            var receivedContexts = new List<object?>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                next.AddTransition("back", initial);
                initial.AddTransition("advance", next, (info) => receivedContexts.Add(info.TriggerContext))
                    .When((info) =>
                    {
                        receivedContexts.Add(info.TriggerContext);
                        return true;
                    });
                initial.OnBeforeExit((info) => receivedContexts.Add(info.TriggerContext));
                next.OnEnter((info) => receivedContexts.Add(info.TriggerContext));
                builder.OnTransitionCompleted((info) => receivedContexts.Add(info.TriggerContext));
            }, "initial", 42)();

            machine.Trigger("advance", triggerContext);

            Assert.Equal(5, receivedContexts.Count);
            Assert.All(receivedContexts, context => Assert.Same(triggerContext, context));
            Assert.Equal(42, machine.Context);

            machine.Trigger("back");

            Assert.Null(receivedContexts.LastOrDefault());
            Assert.Equal(6, receivedContexts.Count);
        }

        [Fact]
        public void TriggerContextIsAvailableOnRejectionEventsAndDoesNotPersist()
        {
            var rejections = new List<TransitionRejectionInfo<string, string, int>>();
            var conditionContext = new object();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("denied", "next").When(info =>
                {
                    Assert.Same(conditionContext, info.TriggerContext);
                    return false;
                });
                initial.AddTransition("loop", initial);
                builder.OnTransitionRejected(rejections.Add);
            }, "initial")();
            var missingContext = new object();
            var loopContext = new object();

            machine.Trigger("missing", missingContext);
            machine.Trigger("denied", conditionContext);
            machine.Trigger("loop", loopContext);
            machine.Trigger("missing");

            Assert.Equal(4, rejections.Count);
            Assert.Equal(
                [
                    TransitionRejectionReason.NoTransitionForAction,
                    TransitionRejectionReason.ConditionsNotMet,
                    TransitionRejectionReason.TargetIsCurrentState,
                    TransitionRejectionReason.NoTransitionForAction,
                ],
                rejections.Select(info => info.Reason));
            Assert.Same(missingContext, rejections[0].TriggerContext);
            Assert.Same(conditionContext, rejections[1].TriggerContext);
            Assert.Same(loopContext, rejections[2].TriggerContext);
            Assert.Null(rejections[3].TriggerContext);
        }

        [Fact]
        public void AnyStateTransitionCallbackRunsFromAnyDefinedState()
        {
            var callbackCount = 0;
            var events = new List<string>();
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var first = builder.AddState("first");
                builder.AddState("reset");

                initial.OnBeforeExit((_) => events.Add("initial-before-exit"))
                    .OnExit((_) => events.Add("initial-exit"))
                    .OnBeforeEnter((_) => events.Add("initial-before-enter"))
                    .OnEnter((_) => events.Add("initial-enter"));
                first.OnBeforeExit((_) => events.Add("first-before-exit"))
                    .OnExit((_) => events.Add("first-exit"))
                    .OnBeforeEnter((_) => events.Add("first-before-enter"))
                    .OnEnter((_) => events.Add("first-enter"));

                builder.AnyState().AddTransition("go", "first");
                builder.AnyState().AddTransition("reset", new Transition<string, string, int>("initial", (_) => callbackCount++));
            }, "initial")();

            machine.Trigger("go");
            machine.Trigger("reset");

            Assert.Equal(1, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
            Assert.Equal(
                [
                    "initial-before-exit", "first-before-enter", "initial-exit", "first-enter",
                    "first-before-exit", "initial-before-enter", "first-exit", "initial-enter",
                ],
                events);
        }

        [Fact]
        public void BranchedTransitionInvokesOnlySelectedBranchCallback()
        {
            var selected = "green";
            var events = new List<string>();
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var green = builder.AddState("green");
                var red = builder.AddState("red");

                initial.OnBeforeExit((_) => events.Add("before-exit"))
                    .OnExit((_) => events.Add("exit"));
                green.OnBeforeEnter((_) => events.Add("green-before-enter"))
                    .OnEnter((_) => events.Add("green-enter"));
                red.OnBeforeEnter((_) => events.Add("red-before-enter"))
                    .OnEnter((_) => events.Add("red-enter"));

                var branches = new Dictionary<string, Transition<string, string, int>>
                {
                    ["green"] = new("green", (info) =>
                    {
                        Assert.Equal("initial", info.FromState);
                        Assert.Equal("green", info.ToState);
                        Assert.Equal("change", info.Via);
                        Assert.Same(expectedMachine, info.Machine);
                        events.Add("green-transition");
                    }),
                    ["red"] = new("red", (_) => events.Add("red-transition")),
                };
                initial.AddBranchedTransition("change", () => selected, branches);
            }, "initial")();
            expectedMachine = machine;

            machine.Trigger("change");

            Assert.Equal(
                ["before-exit", "green-before-enter", "green-transition", "exit", "green-enter"],
                events);
            Assert.Equal("green", machine.CurrentState);
        }

        [Fact]
        public void BranchedTransitionWithoutMatchingBranchDoesNotInvokeBranchCallbacks()
        {
            var callbacks = new List<string>();
            TransitionRejectionInfo<string, string, int>? rejection = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("green");
                builder.AddState("red");
                var branches = new Dictionary<string, Transition<string, string, int>>
                {
                    ["green"] = new("green", (_) => callbacks.Add("green")),
                    ["red"] = new("red", (_) => callbacks.Add("red")),
                };
                initial.AddBranchedTransition("change", () => "blue", branches);
                builder.OnTransitionRejected((info) => rejection = info);
            }, "initial")();

            machine.Trigger("change");

            Assert.Empty(callbacks);
            Assert.Equal("initial", machine.CurrentState);
            Assert.NotNull(rejection);
            Assert.Equal("initial", rejection.Value.CurrentState);
            Assert.Equal("change", rejection.Value.Action);
            Assert.Equal(TransitionRejectionReason.ConditionsNotMet, rejection.Value.Reason);
            Assert.Same(machine, rejection.Value.Machine);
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
                var next = builder.AddState("next");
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
                initial.OnBeforeExit((_) => callbackCount++);
                next.OnBeforeEnter((_) => callbackCount++);
                initial.OnExit((_) => callbackCount++);
                next.OnEnter((_) => callbackCount++);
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
                var next = builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => callbackCount++))
                    .When((_) => true);
                initial.OnBeforeExit((_) => callbackCount++);
                next.OnBeforeEnter((_) => callbackCount++);
                initial.OnExit((_) => callbackCount++);
                next.OnEnter((_) => callbackCount++);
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
                initial.OnBeforeExit((_) => callbackCount++);
                initial.OnBeforeEnter((_) => callbackCount++);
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
                initial.OnBeforeExit((_) => callbackCount++);
                next.OnBeforeEnter((_) => callbackCount++);
                initial.OnExit((_) => callbackCount++);
                next.OnEnter((_) => callbackCount++);
            }, "initial")();

            machine.Trigger("unknown");

            Assert.Equal(0, callbackCount);
            Assert.Equal("initial", machine.CurrentState);
        }
    }
}