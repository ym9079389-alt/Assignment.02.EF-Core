using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Assignment._02.EF_Core
{
    internal class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BadgeNumber).IsRequired();
            builder.Property(b => b.IssuedOn).IsRequired();
            builder.Property(b => b.Tier)
                   .IsRequired()
                   .HasConversion<string>()   // stored as "Standard" / "VIP"
                   .HasMaxLength(20);

            builder.HasIndex(I => I.BadgeNumber).IsUnique();

            builder.HasOne(O => O.Attendee)
                   .WithOne(O => O.Badge)
                   .HasForeignKey<Badge>(b => b.AttendeeId)
                   .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
