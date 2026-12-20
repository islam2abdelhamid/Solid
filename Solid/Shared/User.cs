using System;
using System.Collections.Generic;
using System.Text;

namespace Solid.Shared
{
    internal class User
    {
        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string PhoneNumber { get; set; }

        public HashSet<NotificationType> EnabledChannels { get; set; } = [];
    }
}
