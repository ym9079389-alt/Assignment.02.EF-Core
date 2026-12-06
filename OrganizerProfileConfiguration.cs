using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02.EF_Core
{
    internal class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.ToTable("OrganizerProfiles");
            builder.HasKey(p => p.Id);

            builder.Property(P => P.Bio).HasMaxLength(500);
            builder.Property(P => P.Website).HasMaxLength(500);
            builder.Property(P => P.Logo).HasMaxLength(500);

            builder.HasOne(O => O.Organizer)
                   .WithOne(O => O.Profile)
                   .HasForeignKey<OrganizerProfile>(F => F.OrganizerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
