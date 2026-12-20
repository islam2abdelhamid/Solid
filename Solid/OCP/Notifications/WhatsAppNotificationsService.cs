using Solid.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class WhatsAppNotificationsService : INotificationsService
    {
        public string NotificationName => NotificationType.Whatsapp.ToString();

        public void Notify(string message)
        {
            Console.WriteLine($"WhatsApp Notifications {message}");
        }
    }
}
