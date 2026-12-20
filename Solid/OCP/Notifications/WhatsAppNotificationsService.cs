using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class WhatsAppNotificationsService : INotificationsService
    {
        public string NotificationName => "Whatsapp";

        public void Notify(string message)
        {
            Console.WriteLine($"WhatsApp Notifications {message}");
        }
    }
}
