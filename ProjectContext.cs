using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Assignment._02.EF_Core
{
    public class ProjectContext : DbContext
    {
        public DbSet<Organizer> Organizer => Set<Organizer>();
        public DbSet<Attendee> Attendees => Set<Attendee>();
        public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Badge> Badges => Set<Badge>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>(e =>
            {
                e.ToTable("Events");
                e.HasKey(e => e.Id);
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.Property(x => x.Description).IsRequired().HasMaxLength(2000);
                e.Property(x => x.StartDate).IsRequired();
                e.Property(x => x.EndDate).IsRequired(false);
                e.Property(x => x.MaxAttendees).IsRequired();

                e.HasOne(e => e.Organizer)
                 .WithMany(o => o.Events)
                 .HasForeignKey(e => e.OrgnizerId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
