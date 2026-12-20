namespace StateNet.Tests
{
    public class TransitionsTest
    {
        [Fact]
        public void FastLinkStatesByName() {
            var machine = StateMachine<State, Action, int>.Factory((machine) => {
                var downloading = machine.AddState(State.DOWNLOADING);
                var paused = machine.AddState(State.PAUSED);

                downloading.AddTransition(Action.PAUSE, State.PAUSED);
                paused.AddTransition(Action.DOWNLOAD, State.DOWNLOADING);
            }, State.DOWNLOADING)();

            Check(machine);
        }

        [Fact]
        public void FastLinkStatesByState() {
            var machine = StateMachine<State, Action, int>.Factory((machine) => {
                var downloading = machine.AddState(State.DOWNLOADING);
                var paused = machine.AddState(State.PAUSED);

                downloading.AddTransition(Action.PAUSE, paused);
                paused.AddTransition(Action.DOWNLOAD, downloading);
            }, State.DOWNLOADING)();

            Check(machine);
        }

        [Fact]
        public void VerboseLinkStatesByName()
        {
            var machine = StateMachine<State, Action, int>.Factory((machine) => {
                var downloading = machine.AddState(State.DOWNLOADING);
                var paused = machine.AddState(State.PAUSED);

                var downloadingToPaused = new Transition<State, Action, int>(State.PAUSED);
                var pausedToDownloading = new Transition<State, Action, int>(State.DOWNLOADING);

                downloading.AddTransition(Action.PAUSE, downloadingToPaused);
                paused.AddTransition(Action.DOWNLOAD, pausedToDownloading);
            }, State.DOWNLOADING)();

            Check(machine);
        }

        [Fact]
        public void VerboseLinkStatesByState()
        {
            var machine = StateMachine<State, Action, int>.Factory((machine) => {
                var downloading = machine.AddState(State.DOWNLOADING);
                var paused = machine.AddState(State.PAUSED);

                var downloadingToPaused = new Transition<State, Action, int>(paused);
                var pausedToDownloading = new Transition<State, Action, int>(downloading);

                downloading.AddTransition(Action.PAUSE, downloadingToPaused);
                paused.AddTransition(Action.DOWNLOAD, pausedToDownloading);
            }, State.DOWNLOADING)();

            Check(machine);
        }

        private static void Check(StateMachine<State, Action, int> machine) {
            Assert.Equal(State.DOWNLOADING, machine.CurrentState);

            for (sbyte i = 0; i <= 2; i++)
            {
                machine.Trigger(Action.PAUSE);
                Assert.Equal(State.PAUSED, machine.CurrentState);
            }

            machine.Trigger(Action.DOWNLOAD);
            Assert.Equal(State.DOWNLOADING, machine.CurrentState);
        }

        private enum State
        {
            DOWNLOADING,
            PAUSED
        }
        private enum Action
        {
            DOWNLOAD,
            PAUSE
        }
    }
}
