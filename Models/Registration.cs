using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    public class Registration
    {
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = default!;
        public int EventId { get; set; }
        public Event Event { get; set; } = default!;
        public string? Note { get; set; }
        public DateTime RegisterAt { get; set; }

    }
}
