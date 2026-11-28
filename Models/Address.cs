using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Task_Session_02_EFCore.Models
{
    [Owned]
    public class Address
    {
        [Required]
        [MaxLength(100)]
        public string Street { get; set; } = default!;
        [Required]
        [MaxLength(100)]
        public string City { get; set; } = default!;
        [Required]
        [MaxLength(100)]
        public string Country { get; set; } = default!;
        [Required]
        [MaxLength(50)]
        public string PostalCode { get; set; } = default!;
    }
}
