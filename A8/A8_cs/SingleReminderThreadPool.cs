using System;
using System.Threading;

namespace A8_cs
{
    public class SingleReminderThreadPool : ISingleReminder
    {
        public int Delay { get; }
        public string Msg { get; }
        public event Action<string> Reminder;

        public SingleReminderThreadPool(string msg, int delay)
        {
            Msg = msg;
            Delay = delay;
        }

        public void Start()
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Thread.Sleep(Delay);
                Reminder?.Invoke(Msg);
            });
        }
    }
}
