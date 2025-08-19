using Microsoft.EntityFrameworkCore;
using HygieneMonitoringApi.Models;

namespace HygieneMonitoringApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ancre> Ancres { get; set; } = default!;
        public DbSet<Infirmier> Infirmiers { get; set; } = default!;
        public DbSet<Zone> Zones { get; set; } = default!;
        public DbSet<EvenementSanitaire> EvenementsSanitaires { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des clés et relations (facultatif pour la V1 simple)
            // Exemple pour EvenementSanitaire
            modelBuilder.Entity<EvenementSanitaire>()
                .HasOne(e => e.Infirmier)
                .WithMany() // Ou WithMany(i => i.Evenements) si vous ajoutez une collection dans Infirmiere
                .HasForeignKey(e => e.InfirmierId);

            // Assurer que DeviceId est unique pour Ancre et TagDeviceId pour Infirmiere
            modelBuilder.Entity<Ancre>()
                .HasIndex(a => a.DeviceId)
                .IsUnique();
            modelBuilder.Entity<Infirmier>()
                .HasIndex(i => i.TagDeviceId)
                .IsUnique();
        }
    }
}