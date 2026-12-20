using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal class EmailNotificationsService : INotificationsService
    {
        public void Notify()
        {
            Console.WriteLine("Email Notifications");
        }
    }
}
