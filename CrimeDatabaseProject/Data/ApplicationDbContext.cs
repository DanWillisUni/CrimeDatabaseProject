using CrimeDatabaseProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CrimeDatabaseProject.Data
{
    // DbContext manages the database connection and maps your entities to tables.
    // It defines how Crimes, CrimeTypes, Notes, and CrimeAudits relate to each other.
    public class CrimeContext : DbContext
    {
        public CrimeContext(DbContextOptions<CrimeContext> options)
        : base(options)
        {
        }

        // Each DbSet represents a table in the database.
        public DbSet<CrimeType> CrimeTypes { get; set; }   // Categories such as Burglary or Fraud
        public DbSet<Crime> Crimes { get; set; }           // Main records of individual crimes
        public DbSet<CrimeAudit> CrimeAudits { get; set; } // History of changes made to crimes
        public DbSet<Note> Notes { get; set; }             // Comments or updates attached to crimes

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map entities to specific table names for clarity
            modelBuilder.Entity<CrimeType>().ToTable("T_CrimeType");
            modelBuilder.Entity<Crime>().ToTable("T_Crime");
            modelBuilder.Entity<Note>().ToTable("T_Note");
            modelBuilder.Entity<CrimeAudit>().ToTable("T_CrimeAudit");

            // A crime must belong to one crime type
            // A crime type can be linked to many crimes
            // This ensures every crime is categorised
            modelBuilder.Entity<Crime>()
                .HasOne(c => c.CrimeType)
                .WithMany(ct => ct.Crimes)
                .HasForeignKey(c => c.CrimeTypeId)
                .IsRequired();

            // A note must belong to one crime
            // A crime can have many notes
            // This allows commentary and updates to be attached to each crime
            modelBuilder.Entity<Note>()
                .HasOne(n => n.Crime)
                .WithMany(c => c.Notes)
                .HasForeignKey(n => n.CrimeId)
                .IsRequired();

            // Seed initial crime types so the system has categories available from the start
            modelBuilder.Entity<CrimeType>().HasData(
                new CrimeType { Id = 1, Name = "Burglary" },
                new CrimeType { Id = 2, Name = "Fraud" },
                new CrimeType { Id = 3, Name = "Assault" }
            );

            // Seed sample crimes that reference the seeded crime types
            // Each crime includes victim and address details
            modelBuilder.Entity<Crime>().HasData(
                new Crime { Id = 1, DateCommitted = new DateTime(2025, 11, 18), CrimeTypeId = 1, VictimName = "John Doe", Postcode = "NR1 1AA", AddressLine1 = "1 The Street", County = "Norfolk" },
                new Crime { Id = 2, DateCommitted = new DateTime(2025, 11, 19), CrimeTypeId = 2, VictimName = "Jane Smith", Postcode = "NR2 2BB", AddressLine1 = "1 The lane", AddressLine2 = "The village", County = "Suffolk" }
            );

            // Seed notes that are linked to the seeded crimes
            // This shows how notes provide narrative updates for each crime
            modelBuilder.Entity<Note>().HasData(
                new Note { Id = 1, DateCreated = DateTime.Now, CrimeId = 1, NoteText = "Investigation started." },
                new Note { Id = 2, DateCreated = DateTime.Now, CrimeId = 2, NoteText = "Suspect interviewed." }
            );
        }
    }
}
