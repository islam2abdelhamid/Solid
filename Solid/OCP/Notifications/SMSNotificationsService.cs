using Solid.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class SMSNotificationsService : INotificationsService
    {
        public string NotificationName => NotificationType.SMS.ToString();

        public void Notify(string message)
        {
            Console.WriteLine($"SMS NotificationsService {message}");
        }
    }
}
