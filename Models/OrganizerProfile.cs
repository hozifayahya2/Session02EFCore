using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    public class OrganizerProfile
    {
        public int OrganizerProfileId { get; set; }
        public string BIO { get; set; } = default!;
        public string? WebsiteLink { get; set; }
        public string? LogoLink { get; set; }
        public Organizer Organizer { get; set; } = default!;
        public int OrganizerId { get; set; }
    }
}
