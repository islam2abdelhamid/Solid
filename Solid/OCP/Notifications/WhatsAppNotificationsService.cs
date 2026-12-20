using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class WhatsAppNotificationsService : INotificationsService
    {
        public void Notify()
        {
            Console.WriteLine("WhatsApp Notifications");
        }

    }
}
