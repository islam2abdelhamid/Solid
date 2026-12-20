
using Solid.Shared;

namespace Solid.OCP.Notifications
{
    internal class NotificationService(
      IEnumerable<INotificationsService> channels)
    {
        public void Notify(User user, string message)
        {
            foreach(var channel in channels)
            {
                if (user.EnabledChannels.Contains(channel.NotificationName))
                {
                    channel.Notify(message);
                }
            }
         
        }
    }
}
