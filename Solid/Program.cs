using Microsoft.Extensions.DependencyInjection;
using Solid.OCP.Notifications;
using Solid.Shared;

ServiceCollection services = new();

services.AddTransient<INotificationsService, EmailNotificationsService>();
services.AddTransient<INotificationsService, SMSNotificationsService>();
services.AddTransient<INotificationsService, WhatsAppNotificationsService>();
services.AddTransient<NotificationService>();

var user = new User
{
    Email = "islam@gmail.com",
    Name = "Islam",
    PhoneNumber = "+20100569445",
    EnabledChannels = [NotificationType.Email.ToString(), NotificationType.SMS.ToString()]
};

var serviceProvider = services.BuildServiceProvider();

var notificationService = serviceProvider.GetRequiredService<NotificationService>();

notificationService.Notify(user, "Hello");