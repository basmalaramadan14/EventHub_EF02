using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configurations
{
    internal class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.ToTable("Registrations").HasKey(r => r.Id);

            builder.Property(r => r.Note)
                   .HasColumnType("varchar")
                   .HasMaxLength(500);

            builder.Property(r => r.RegisteredAt)
                   .IsRequired();

            builder.HasOne(r => r.Attendee)
                   .WithMany(a => a.Registrations)
                   .HasForeignKey(r => r.AttendeeId);

            builder.HasOne(r => r.Event)
                   .WithMany(e => e.Registrations)
                   .HasForeignKey(r => r.EventId);

            builder.HasIndex(r => new { r.AttendeeId, r.EventId })
                   .IsUnique();
        }
    }
}