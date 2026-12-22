using System.Collections.Generic;

namespace A10_cs
{
    public class Notifable
    {
        public List<string> Messages = new List<string>();

        public virtual string Notif(string message)
        {
            Messages.Add(message);
            return message;
        }
    }

    public class Email : Notifable
    {
        public override string Notif(string message)
        {
            string formatted = $"Sent email : {message}";
            Messages.Add(formatted);
            return formatted;
        }
    }

    public class Mobile : Notifable
    {
        public override string Notif(string message)
        {
            string formatted = $"Sent short message : {message}";
            Messages.Add(formatted);
            return formatted;
        }
    }
}
