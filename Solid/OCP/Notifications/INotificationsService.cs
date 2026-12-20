using Solid.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.OCP.Notifications
{
    internal interface INotificationsService
    {
        NotificationType NotificationName { get; }
        void Notify(string message);
    }
}
