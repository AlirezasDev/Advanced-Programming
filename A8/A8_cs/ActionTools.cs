using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace A8_cs
{
    public static class ActionTools
    {
        public static long CallSequential(params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            foreach (var action in actions)
            {
                action?.Invoke();
            }
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public static long CallParallel(params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            var tasks = new Task[actions.Length];
            for (int i = 0; i < actions.Length; i++)
            {
                var act = actions[i];
                tasks[i] = Task.Run(() => act?.Invoke());
            }
            Task.WaitAll(tasks);
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public static long CallParallelThreadSafe(int count, params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            object gate = new object();
            var tasks = new Task[actions.Length];
            for (int i = 0; i < actions.Length; i++)
            {
                var act = actions[i];
                tasks[i] = Task.Run(() =>
                {
                    for (int k = 0; k < count; k++)
                    {
                        lock (gate)
                        {
                            act?.Invoke();
                        }
                    }
                });
            }
            Task.WaitAll(tasks);
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public static async Task<long> CallSequentialAsync(params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            await Task.Run(() =>
            {
                foreach (var action in actions)
                {
                    action?.Invoke();
                }
            });
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public static async Task<long> CallParallelAsync(params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            var tasks = new Task[actions.Length];
            for (int i = 0; i < actions.Length; i++)
            {
                var act = actions[i];
                tasks[i] = Task.Run(() => act?.Invoke());
            }
            await Task.WhenAll(tasks);
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public static async Task<long> CallParallelThreadSafeAsync(int count, params Action[] actions)
        {
            var sw = Stopwatch.StartNew();
            object gate = new object();
            var tasks = new Task[actions.Length];
            for (int i = 0; i < actions.Length; i++)
            {
                var act = actions[i];
                tasks[i] = Task.Run(() =>
                {
                    for (int k = 0; k < count; k++)
                    {
                        lock (gate)
                        {
                            act?.Invoke();
                        }
                    }
                });
            }
            await Task.WhenAll(tasks);
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}
