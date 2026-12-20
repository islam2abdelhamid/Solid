using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class SMSNotificationsService : INotificationsService
    {
        public string NotificationName => "SMS";

        public void Notify()
        {
            Console.WriteLine("SMS NotificationsService");
        }
    }
}
