using Microsoft.EntityFrameworkCore;
using SalonBooking.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SalonBooking.Data
{
    public class SalonContext : DbContext
    {
        public SalonContext(DbContextOptions<SalonContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Client { get; set; }
        public DbSet<Stylist> Stylist { get; set; }
        public DbSet<Service> Service { get; set; }
        public DbSet<Appointment> Appointment { get; set; }
        public DbSet<AppointmentService> AppointmentService { get; set; }

        //config cheia compusă pentru tabelul de legătură
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //ne asig ca relatia m:m funcționează corect
            modelBuilder.Entity<AppointmentService>()
                .HasOne(asvc => asvc.Appointment)
                .WithMany(a => a.AppointmentServices)
                .HasForeignKey(asvc => asvc.AppointmentID);

            modelBuilder.Entity<AppointmentService>()
                .HasOne(asvc => asvc.Service)
                .WithMany(s => s.AppointmentServices)
                .HasForeignKey(asvc => asvc.ServiceID);
        }
    }
}