using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = default!;
        [MaxLength(50)]
        public string? CompanyName { get; set; }
        public bool VerifiedStatus { get; set; }
        public OrganizerProfile? Profile { get; set; }
        public List<Event> Events { get; set; }
    }
}
