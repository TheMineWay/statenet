using StateNet.Info;

namespace StateNet.Tests
{
    public class MachineEventsTest
    {
        [Fact]
        public void TransitionCompletedRunsAfterStateEventsAndSupportsMultipleHandlers()
        {
            var events = new List<string>();
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", (_) => events.Add("transition")));
                initial.OnExit((_) => events.Add("exit"));
                next.OnEnter((_) => events.Add("enter"));
                builder.OnTransitionCompleted((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("completed-1");
                });
                builder.OnTransitionCompleted((info) =>
                {
                    AssertTransitionInfo(info);
                    Assert.Equal("next", info.Machine.CurrentState);
                    events.Add("completed-2");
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

            Assert.Equal(["transition", "exit", "enter", "completed-1", "completed-2"], events);
        }

        [Fact]
        public void RejectedTransitionEventsReportEachRejectionReasonInRegistrationOrder()
        {
            var received = new List<TransitionRejectionInfo<string, string, int>>();
            var callbacks = new List<string>();
            var completedCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("denied", new Transition<string, string, int>("next")).When((_) => false);
                initial.AddTransition("denied", new Transition<string, string, int>("next")).When((_) => false);
                initial.AddTransition("loop", initial);
                builder.OnTransitionRejected((info) =>
                {
                    received.Add(info);
                    callbacks.Add($"first-{info.Action}");
                });
                builder.OnTransitionRejected((info) => callbacks.Add($"second-{info.Action}"));
                builder.OnTransitionCompleted((_) => completedCount++);
            }, "initial")();

            machine.Trigger("unknown");
            machine.Trigger("denied");
            machine.Trigger("loop");

            Assert.Equal(
                [
                    TransitionRejectionReason.NoTransitionForAction,
                    TransitionRejectionReason.ConditionsNotMet,
                    TransitionRejectionReason.TargetIsCurrentState,
                ],
                received.Select(info => info.Reason));
            Assert.Equal(["unknown", "denied", "loop"], received.Select(info => info.Action));
            Assert.All(received, info =>
            {
                Assert.Equal("initial", info.CurrentState);
                Assert.Equal(info.CurrentState, info.Machine.CurrentState);
                Assert.Same(machine, info.Machine);
            });
            Assert.Equal(
                [
                    "first-unknown", "second-unknown",
                    "first-denied", "second-denied",
                    "first-loop", "second-loop",
                ],
                callbacks);
            Assert.Equal(0, completedCount);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void SuccessfulFallbackDoesNotRaiseTransitionRejected()
        {
            var rejectedCount = 0;
            var completedCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next");
                initial.AddTransition("advance", "next").When((_) => false);
                initial.AddTransition("advance", "next");
                builder.OnTransitionRejected((_) => rejectedCount++);
                builder.OnTransitionCompleted((_) => completedCount++);
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(0, rejectedCount);
            Assert.Equal(1, completedCount);
            Assert.Equal("next", machine.CurrentState);
        }

        [Fact]
        public void SetStateDoesNotRaiseTransitionOutcomeEvents()
        {
            var completedCount = 0;
            var rejectedCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.AddState("initial");
                builder.AddState("next");
                builder.OnTransitionCompleted((_) => completedCount++);
                builder.OnTransitionRejected((_) => rejectedCount++);
            }, "initial")();

            machine.SetState("next");

            Assert.Equal(0, completedCount);
            Assert.Equal(0, rejectedCount);
        }

        [Fact]
        public void TransitionCompletedRunsAfterAnEarlierCallbackThrows()
        {
            var completedCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                builder.AddState("next").OnEnter((_) => throw new InvalidOperationException("enter failed"));
                initial.AddTransition("advance", "next");
                builder.OnTransitionCompleted((_) => completedCount++);
            }, "initial")();

            machine.Trigger("advance");

            Assert.Equal(1, completedCount);
            Assert.Equal("next", machine.CurrentState);
        }

        [Fact]
        public void ContextChangedRunsForUnequalSetAndMutateValuesOnly()
        {
            var observed = new List<string>();
            StateMachine<string, string, int>? expectedMachine = null;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.OnContextChanged((info) =>
                {
                    Assert.Same(expectedMachine, info.Machine);
                    Assert.Equal(info.CurrentContext, info.Machine.Context);
                    observed.Add($"first:{info.PreviousContext}->{info.CurrentContext}");
                });
                builder.OnContextChanged((info) =>
                    observed.Add($"second:{info.PreviousContext}->{info.CurrentContext}"));
            }, "initial", 1)();
            expectedMachine = machine;

            machine.SetContext(1);
            Assert.Equal(2, machine.MutateContext(context => context + 1));
            Assert.Equal(2, machine.MutateContext(context => context));
            machine.SetContext(2);
            Assert.Equal(3, machine.MutateContext(context => context + 1));

            Assert.Equal(
                [
                    "first:1->2", "second:1->2",
                    "first:2->3", "second:2->3",
                ],
                observed);
            Assert.Equal(3, machine.Context);
        }

        [Fact]
        public void ContextChangedReportsNullAndNonNullValues()
        {
            var changes = new List<ContextChangedInfo<string, string, string?>>();
            var machine = StateMachine<string, string, string?>.Factory((builder) =>
            {
                builder.OnContextChanged(changes.Add);
            }, "initial", null)();

            machine.SetContext("available");
            machine.SetContext(null);

            Assert.Equal(2, changes.Count);
            Assert.Null(changes[0].PreviousContext);
            Assert.Equal("available", changes[0].CurrentContext);
            Assert.Equal("available", changes[1].PreviousContext);
            Assert.Null(changes[1].CurrentContext);
            Assert.All(changes, info => Assert.Same(machine, info.Machine));
        }

        [Fact]
        public void ContextChangeEventIsNotRaisedWhenMutationThrows()
        {
            var changedCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.OnContextChanged((_) => changedCount++);
            }, "initial", 1)();

            Assert.Throws<InvalidOperationException>(() =>
                machine.MutateContext(_ => throw new InvalidOperationException("mutation failed")));

            Assert.Equal(1, machine.Context);
            Assert.Equal(0, changedCount);
        }

        [Fact]
        public void InitializationCallbacksRunAfterFactoryBuilderAndOncePerMachine()
        {
            var events = new List<string>();
            var initializedMachines = new List<StateMachine<string, string, int>>();
            var blueprint = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.OnInitialized(machine =>
                {
                    Assert.Equal("initial", machine.CurrentState);
                    Assert.Contains("initial", machine.GetStates());
                    Assert.Contains("next", machine.GetStates());
                    initializedMachines.Add(machine);
                    events.Add("first");
                });
                builder.OnInitialized((_) => events.Add("second"));
                builder.AddState("initial");
                builder.AddState("next");
            }, "initial", 7);

            var firstMachine = blueprint();
            var secondMachine = blueprint();

            Assert.Equal(["first", "second", "first", "second"], events);
            Assert.Equal(2, initializedMachines.Count);
            Assert.Same(firstMachine, initializedMachines[0]);
            Assert.Same(secondMachine, initializedMachines[1]);
            Assert.Equal(7, firstMachine.Context);
        }

        [Fact]
        public void InitializationCallbackRegisteredAfterFactoryRunsImmediately()
        {
            var machine = StateMachine<string, string, int>.Factory((_) => { }, "initial")();
            var initialized = false;

            machine.OnInitialized(value =>
            {
                initialized = true;
                Assert.Same(machine, value);
            });

            Assert.True(initialized);
        }

        [Fact]
        public void MutableFactoryAlsoRaisesInitializationAfterBuilding()
        {
            var initialized = false;
            var machine = MutableStateMachine<string, string, int>.Factory((builder) =>
            {
                builder.AddState("initial");
                builder.OnInitialized(value =>
                {
                    initialized = true;
                    Assert.Contains("initial", value.GetStates());
                });
            }, "initial")();

            Assert.True(initialized);
            Assert.Equal("initial", machine.CurrentState);
        }

        [Fact]
        public void InitializationCallbackIsNotRaisedWhenBuilderFails()
        {
            var initialized = false;
            var blueprint = StateMachine<string, string, int>.Factory((builder) =>
            {
                builder.OnInitialized((_) => initialized = true);
                throw new InvalidOperationException("builder failed");
            }, "initial");

            Assert.Throws<InvalidOperationException>(() => blueprint());

            Assert.False(initialized);
        }

        [Fact]
        public async Task AsyncMachineCallbacksAreStartedWithoutBlockingFactoryOrOperations()
        {
            var releaseCallbacks = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var initialized = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var transition = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var rejected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var contextChanged = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var machine = StateMachine<string, string, int>.Factory(builder =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                initial.AddTransition("advance", new Transition<string, string, int>("next", async _ =>
                {
                    transition.SetResult();
                    await releaseCallbacks.Task;
                }));
                builder.OnInitialized(async _ =>
                {
                    initialized.SetResult();
                    await releaseCallbacks.Task;
                });
                builder.OnTransitionCompleted(async _ =>
                {
                    completed.SetResult();
                    await releaseCallbacks.Task;
                });
                builder.OnTransitionRejected(async _ =>
                {
                    rejected.SetResult();
                    await releaseCallbacks.Task;
                });
                builder.OnContextChanged(async _ =>
                {
                    contextChanged.SetResult();
                    await releaseCallbacks.Task;
                });
            }, "initial")();

            Assert.True(initialized.Task.IsCompleted);
            machine.Trigger("advance");
            machine.Trigger("missing");
            machine.SetContext(1);

            await Task.WhenAll(
                transition.Task,
                completed.Task,
                rejected.Task,
                contextChanged.Task).WaitAsync(TimeSpan.FromSeconds(5));

            Assert.Equal("next", machine.CurrentState);
            Assert.Equal(1, machine.Context);
            releaseCallbacks.SetResult();
        }

        [Fact]
        public void MachineEventsCanBeRegisteredAfterOperationAndStayInstanceScoped()
        {
            var blueprint = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var next = builder.AddState("next");
                initial.AddTransition("advance", next);
                next.AddTransition("back", initial);
            }, "initial", 0);
            var firstMachine = blueprint();
            var secondMachine = blueprint();

            firstMachine.Trigger("advance");
            Assert.Equal("next", firstMachine.CurrentState);

            var events = new List<string>();
            firstMachine.OnTransitionCompleted(info =>
            {
                Assert.Same(firstMachine, info.Machine);
                events.Add($"completed:{info.FromState}->{info.ToState}");
            });
            firstMachine.OnTransitionRejected(info =>
            {
                Assert.Same(firstMachine, info.Machine);
                events.Add($"rejected:{info.CurrentState}:{info.Action}");
            });
            firstMachine.OnContextChanged(info =>
            {
                Assert.Same(firstMachine, info.Machine);
                events.Add($"context:{info.PreviousContext}->{info.CurrentContext}");
            });
            firstMachine.OnInitialized(machine =>
            {
                Assert.Same(firstMachine, machine);
                events.Add("initialized");
            });

            firstMachine.Trigger("back");
            firstMachine.Trigger("missing");
            firstMachine.SetContext(1);

            secondMachine.Trigger("advance");
            secondMachine.Trigger("missing");
            secondMachine.SetContext(2);

            Assert.Equal(
                [
                    "initialized",
                    "completed:next->initial",
                    "rejected:initial:missing",
                    "context:0->1",
                ],
                events);
            Assert.Equal("initial", firstMachine.CurrentState);
            Assert.Equal("next", secondMachine.CurrentState);
            Assert.Equal(1, firstMachine.Context);
            Assert.Equal(2, secondMachine.Context);
        }
    }
}
