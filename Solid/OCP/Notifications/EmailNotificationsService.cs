using Solid.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class EmailNotificationsService : INotificationsService
    {
        public string NotificationName => NotificationType.Email.ToString();

        public void Notify(string message)
        {
            Console.WriteLine($"Email Notifications {message}");
        }
    }
}
