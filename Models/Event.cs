using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public int MaxAttendees { get; set; }
        public Organizer Organizer { get; set; } = default!;

        public int OrganizerId { get; set; }
        public int? ParentEventId { get; set; }
        public List<Event> Sessions { get; set; } = new();
        public Event? ParentEvent { get; set; }
        public List<Registration> Registrations { get; set; } = new();

    }
}
