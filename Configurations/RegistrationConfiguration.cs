using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Session_02_EFCore.Models;

namespace Task_Session_02_EFCore.Configurations
{
    internal class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.ToTable("Registerations").HasKey(e => new { e.EventId, e.AttendeeId });
            builder.Property(r => r.Note).HasMaxLength(250);
            builder.Property(r => r.RegisterAt).IsRequired().HasDefaultValueSql("GETDATE()");

            builder.HasOne(r => r.Attendee)
                   .WithMany(r => r.Registrations)
                   .HasForeignKey(r => r.AttendeeId);
        }
    }
}
