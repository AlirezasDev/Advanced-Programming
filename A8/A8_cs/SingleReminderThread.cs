using System;
using System.Threading;

namespace A8_cs
{
    public class SingleReminderThread : ISingleReminder
    {
        private Thread _reminderThread;
        public int Delay { get; }
        public string Msg { get; }
        public event Action<string> Reminder;

        public SingleReminderThread(string msg, int delay)
        {
            Msg = msg;
            Delay = delay;
        }

        public void Start()
        {
            _reminderThread = new Thread(() =>
            {
                Thread.Sleep(Delay);
                Reminder?.Invoke(Msg);
            })
            {
                IsBackground = true
            };
            _reminderThread.Start();
        }
    }
}
