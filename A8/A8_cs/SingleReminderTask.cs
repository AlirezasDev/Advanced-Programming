using System;
using System.Threading.Tasks;

namespace A8_cs
{
    public class SingleReminderTask : ISingleReminder
    {
        private Task _reminderTask;
        public int Delay { get; }
        public string Msg { get; }
        public event Action<string> Reminder;

        public SingleReminderTask(string msg, int delay)
        {
            Msg = msg;
            Delay = delay;
        }

        public void Start()
        {
            _reminderTask = Task.Delay(Delay).ContinueWith(_ => Reminder?.Invoke(Msg));
        }
    }
}
