using Microsoft.EntityFrameworkCore;
using OncoScanAI.API.Models;

namespace OncoScanAI.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext
        (
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<XrayImage> XrayImages { get; set; }

        public DbSet<DetectionResult> DetectionResults { get; set; }

        public DbSet<SegmentationResult> SegmentationResults { get; set; }

        public DbSet<Report> Reports { get; set; }

        public DbSet<ChatMessage> ChatMessages { get; set; }

        // =========================================
        // Relations
        // =========================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<XrayImage>()
            .HasOne(x => x.Patient)
            .WithMany(p => p.XrayImages)
            .HasForeignKey(x => x.PatientID)
            .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<DetectionResult>()
            .HasOne(d => d.XrayImage)
            .WithMany(x => x.DetectionResults)
            .HasForeignKey(d => d.ImageID)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
            .HasOne(r => r.Patient)
            .WithMany(p => p.Reports)
            .HasForeignKey(r => r.PatientID)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
            .HasOne(r => r.XrayImage)
            .WithMany()
            .HasForeignKey(r => r.ImageID)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChatMessage>()
            .HasOne(c => c.Patient)
            .WithMany()
            .HasForeignKey(c => c.PatientID)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}