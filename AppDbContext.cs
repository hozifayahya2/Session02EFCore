using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Task_Session_02_EFCore.Configurations;
using Task_Session_02_EFCore.Models;

namespace Task_Session_02_EFCore
{
    public class AppDbContextv : DbContext
    {


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Database=EventHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Attendee> Attendees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
            modelBuilder.ApplyConfiguration(new EventConfigurations());
            modelBuilder.ApplyConfiguration(new BadgeConfiguration());
            modelBuilder.ApplyConfiguration(new RegistrationConfiguration());
        }

        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries()
                                       .Where(e => e.Entity is Event && e.State == EntityState.Modified);

            var entries2 = ChangeTracker.Entries()
                                       .Where(e => e.Entity is Event && e.State == EntityState.Added);
            foreach (var item in entries)
            {
                item.Property("ModifiedAt").CurrentValue = DateTime.UtcNow;
            }
            foreach (var item in entries2)
            {
                item.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
            }

            return base.SaveChanges();
        }
    }
}
