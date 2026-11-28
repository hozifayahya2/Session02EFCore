using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    [Table("Attendees")]
    public class Attendee
    {
        [Key]
        public int AttendeeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = default!;
        [EmailAddress]
        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = default!;
        [Required]
        public Address HomeAddress { get; set; }
        public Badge? Badge { get; set; }
        public List<Registration> Registrations { get; set; } = new();
    }

    
}
