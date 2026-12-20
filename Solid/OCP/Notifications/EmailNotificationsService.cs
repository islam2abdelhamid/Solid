using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class EmailNotificationsService : INotificationsService
    {
        public string NotificationName => "Email";

        public void Notify(string message)
        {
            Console.WriteLine($"Email Notifications {message}");
        }
    }
}
