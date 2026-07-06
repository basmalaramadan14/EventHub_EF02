using EventHub.Configurations;
using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = . ; Database = EventHubDB ; Trusted_Connection = True ; TrustServerCertificate = true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Event Config
            modelBuilder.Entity<Event>(EN =>
            {
                EN.ToTable("Events").HasKey(E => E.Id);
                EN.Property(E => E.Title).HasColumnType("varchar").HasMaxLength(200).IsRequired();
                EN.Property(E => E.Description).HasColumnType("varchar").HasMaxLength(1000);
                EN.Property(E => E.StartDate).IsRequired();
                EN.Property(E => E.MaxAttendees).IsRequired();

                EN.HasOne(E => E.Organizer)
                  .WithMany(O => O.Events)
                  .HasForeignKey(E => E.OrganizerId);

                EN.HasOne(E => E.ParentEvent)
                  .WithMany(E => E.Sessions)
                  .HasForeignKey(E => E.ParentEventId);

                EN.Property<DateTime>("CreatedAt");
                EN.Property<DateTime>("ModifiedAt");
            });
            #endregion

            #region Attendee Config
            modelBuilder.Entity<Attendee>(EN =>
            {
                EN.ToTable("Attendees").HasKey(A => A.Id);
                EN.Property(A => A.FullName).HasColumnType("varchar").HasMaxLength(150).IsRequired();
                EN.Property(A => A.Email).HasColumnType("varchar").HasMaxLength(250).IsRequired();
                EN.HasIndex(A => A.Email).IsUnique();

                EN.OwnsOne(A => A.HomeAddress, address =>
                {
                    address.Property(x => x.Street).HasColumnName("Street");
                    address.Property(x => x.City).HasColumnName("City");
                    address.Property(x => x.Country).HasColumnName("Country");
                    address.Property(x => x.PostalCode).HasColumnName("PostalCode");
                });
            });
            #endregion

            modelBuilder.ApplyConfiguration<Badge>(new BadgeConfiguration());
            modelBuilder.ApplyConfiguration<Registration>(new RegistrationConfiguration());
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}