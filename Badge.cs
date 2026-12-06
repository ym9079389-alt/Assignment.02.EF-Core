using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment._02.EF_Core
{
    public enum BadgeTier
    {
        Standard = 1,
        VIP = 2
    }
    public class Badge
    {
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime IssuedOn { get; set; }
        public BadgeTier Tier { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = null!;
    }
}
