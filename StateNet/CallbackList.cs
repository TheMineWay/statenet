using System.Diagnostics;

namespace StateNet
{
    internal sealed class CallbackList<T>
    {
        private readonly List<(Delegate Source, Action<T> Invoke)> callbacks = [];

        public void Add(Action<T> callback) =>
            callbacks.Add((callback, callback));

        public void Add(Delegate source, Action<T> callback) =>
            callbacks.Add((source, callback));

        public void Add(Func<T, Task> callback) =>
            callbacks.Add((callback, value => CallbackRunner.Invoke(() => callback(value))));

        public void Remove(Delegate callback)
        {
            var index = callbacks.FindLastIndex(item => item.Source.Equals(callback));
            if (index >= 0) callbacks.RemoveAt(index);
        }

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

    internal static class CallbackRunner
    {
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
