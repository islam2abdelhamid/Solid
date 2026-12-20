using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal interface INotificationsService
    {
        string NotificationName { get; }
        void Notify(string message);
    }
}
