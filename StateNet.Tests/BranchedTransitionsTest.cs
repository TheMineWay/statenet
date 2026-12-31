namespace StateNet.Tests
{
    public class BranchedTransitionsTest
    {
        [Fact]
        public void TestBasicMachine()
        {
            int rounds = 0;
            bool Evaluate()
            {
                return rounds % 2 == 0;
            }

            var machine = StateMachine<string, string, int>.Factory((m) => {
                var s0 = m.AddState("s0");
                var s1a = m.AddState("s1a");
                var s1b = m.AddState("s1b");
                var s2 = m.AddState("s2");

                var branches = new Dictionary<bool, Transition<string, string, int>>() {
                    { true, new(s1a) },
                    { false, new(s1b) }
                };
                s0.AddBranchedTransition("next", Evaluate, branches);

                s1a.AddTransition("next", s2);
                s1b.AddTransition("next", s2);
                s2.AddTransition("next", s0);

                s0.OnEnter((_) => rounds++);
            }, "s0")();

            Assert.Equal("s0", machine.CurrentState);
            Assert.Equal(0, rounds);

            machine.Trigger("next");
            Assert.Equal("s1a", machine.CurrentState);

            machine.Trigger("next");
            Assert.Equal("s2", machine.CurrentState);

            machine.Trigger("next");
            Assert.Equal("s0", machine.CurrentState);
            Assert.Equal(1, rounds);

            machine.Trigger("next");
            Assert.Equal("s1b", machine.CurrentState);
        }

        [Fact]
        public void BranchEvaluatorRunsOnceWhenLaterBranchMatches()
        {
            var evaluationCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var first = builder.AddState("first");
                var second = builder.AddState("second");

                initial.AddBranchedTransition("choose", () =>
                {
                    evaluationCount++;
                    return 1;
                }, new Dictionary<int, Transition<string, string, int>>
                {
                    { 0, new(first) },
                    { 1, new(second) }
                });
            }, "initial")();

            machine.Trigger("choose");

            Assert.Equal("second", machine.CurrentState);
            Assert.Equal(1, evaluationCount);
        }

        [Fact]
        public void BranchEvaluatorRunsOnceWhenNoBranchMatches()
        {
            var evaluationCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var first = builder.AddState("first");
                var second = builder.AddState("second");

                initial.AddBranchedTransition("choose", () =>
                {
                    evaluationCount++;
                    return 2;
                }, new Dictionary<int, Transition<string, string, int>>
                {
                    { 0, new(first) },
                    { 1, new(second) }
                });
            }, "initial")();

            machine.Trigger("choose");

            Assert.Equal("initial", machine.CurrentState);
            Assert.Equal(1, evaluationCount);
        }

        [Fact]
        public void BranchEvaluatorRunsOnlyWhenBranchTransitionsAreReached()
        {
            var evaluationCount = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var priority = builder.AddState("priority");
                var branch = builder.AddState("branch");

                initial.AddTransition("choose", priority).When((_) => true);
                initial.AddBranchedTransition("choose", () =>
                {
                    evaluationCount++;
                    return 0;
                }, new Dictionary<int, Transition<string, string, int>>
                {
                    { 0, new(branch) }
                });
            }, "initial")();

            machine.Trigger("choose");

            Assert.Equal("priority", machine.CurrentState);
            Assert.Equal(0, evaluationCount);
        }

        [Fact]
        public void BranchEvaluatorIsReevaluatedOnEachTrigger()
        {
            var evaluationCount = 0;
            var selectedBranch = 0;
            var machine = StateMachine<string, string, int>.Factory((builder) =>
            {
                var initial = builder.AddState("initial");
                var first = builder.AddState("first");
                var second = builder.AddState("second");

                initial.AddBranchedTransition("choose", () =>
                {
                    evaluationCount++;
                    return selectedBranch;
                }, new Dictionary<int, Transition<string, string, int>>
                {
                    { 0, new(first) },
                    { 1, new(second) }
                });

                first.AddTransition("reset", initial);
                second.AddTransition("reset", initial);
            }, "initial")();

            machine.Trigger("choose");
            Assert.Equal("first", machine.CurrentState);

            machine.Trigger("reset");
            selectedBranch = 1;
            machine.Trigger("choose");

            Assert.Equal("second", machine.CurrentState);
            Assert.Equal(2, evaluationCount);
        }
    }
}
