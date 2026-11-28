using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    public class Badge
    {
        public int BadgeId { get; set; }
        public string BadgeNumber { get; set; } = default!;
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
