using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Session_02_EFCore.Models;

namespace Task_Session_02_EFCore.Configurations
{
    public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.HasKey(o => o.OrganizerProfileId);
            builder.Property(p => p.BIO).HasMaxLength(500)
                                        .IsRequired();

            builder.Property(o => o.WebsiteLink).HasMaxLength(300);

            builder.Property(o => o.LogoLink).HasMaxLength(200);

            builder.HasOne(o => o.Organizer)
                   .WithOne(o => o.Profile)
                   .HasForeignKey<OrganizerProfile>(o => o.OrganizerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
