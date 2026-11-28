using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Session_02_EFCore.Models;

namespace Task_Session_02_EFCore.Configurations
{
    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges").HasKey(b => b.BadgeId);
            builder.Property(b => b.BadgeNumber).IsRequired().HasMaxLength(50);
            builder.Property(b => b.IssuedDate).HasDefaultValueSql("GETDATE()");
            builder.HasOne(b => b.Attendee)
                   .WithOne(b => b.Badge)
                   .HasForeignKey<Badge>(b => b.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
