using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Session_02_EFCore.Models;

namespace Task_Session_02_EFCore.Configurations
{
    public class EventConfigurations : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events").HasKey(e => e.EventId);
            builder.Property(e => e.Title).IsRequired().HasMaxLength(30);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
            builder.Property(e => e.StartedAt).IsRequired();
            builder.Property(e => e.EndedAt).IsRequired(false);
            builder.Property(e => e.MaxAttendees).IsRequired();

            builder.HasOne(e => e.Organizer)
                   .WithMany(e => e.Events)
                   .HasForeignKey(e => e.OrganizerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentEvent)
                   .WithMany(e => e.Sessions)
                   .HasForeignKey(e => e.ParentEventId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");

            builder.Property<DateTime>("ModifiedAt").HasDefaultValueSql("GETDATE()");
        }
    }
}
