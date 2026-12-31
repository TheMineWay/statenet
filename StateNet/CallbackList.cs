using System.Diagnostics;

namespace StateNet
{
    /// <summary>Stores callbacks and preserves their original delegates for later removal.</summary>
    internal sealed class CallbackList<T>
    {
        private readonly List<(Delegate Source, Action<T> Invoke)> callbacks = [];

        /// <summary>Adds a callback to run for each published value.</summary>
        public void Add(Action<T> callback) =>
            callbacks.Add((callback, callback));

        /// <summary>Adds an invocation wrapper while retaining its source delegate for removal.</summary>
        public void Add(Delegate source, Action<T> callback) =>
            callbacks.Add((source, callback));

        /// <summary>Adds an asynchronous callback and observes its completion through the callback runner.</summary>
        public void Add(Func<T, Task> callback) =>
            callbacks.Add((callback, value => CallbackRunner.Invoke(() => callback(value))));

        /// <summary>Removes the most recently added callback matching the supplied delegate.</summary>
        public void Remove(Delegate callback)
        {
            var index = callbacks.FindLastIndex(item => item.Source.Equals(callback));
            if (index >= 0) callbacks.RemoveAt(index);
        }

        /// <summary>Invokes a snapshot of registered callbacks so changes during invocation do not alter this dispatch.</summary>
        public void Invoke(T value)
        {
            foreach (var callback in callbacks.ToArray())
            {
                try
                {
                    callback.Invoke(value);
                }
                catch (Exception exception)
                {
                    CallbackRunner.Report(exception);
                }
            }
        }
    }

    /// <summary>Runs callbacks without allowing their failures to escape into state-machine execution.</summary>
    internal static class CallbackRunner
    {
        /// <summary>Runs a synchronous callback and reports any exception it raises.</summary>
        public static void Invoke(Action callback)
        {
            try
            {
                callback();
            }
            catch (Exception exception)
            {
                Report(exception);
            }
        }

        /// <summary>Starts an asynchronous callback and observes failures from both invocation and completion.</summary>
        public static void Invoke(Func<Task> callback)
        {
            try
            {
                var task = callback();
                if (task is null)
                {
                    Report(new InvalidOperationException("An asynchronous callback returned null."));
                    return;
                }

                _ = ObserveAsync(task);
            }
            catch (Exception exception)
            {
                Report(exception);
            }
        }

        /// <summary>Observes an asynchronous callback's eventual failure.</summary>
        private static async Task ObserveAsync(Task task)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                Report(exception);
            }
        }

        /// <summary>Writes a callback failure to the configured trace listeners.</summary>
        public static void Report(Exception exception)
        {
            try
            {
                Trace.TraceError("StateNet callback failed: {0}", exception);
            }
            catch
            {
                // Callback failures must not escape through machine execution.
            }
        }
    }
}
