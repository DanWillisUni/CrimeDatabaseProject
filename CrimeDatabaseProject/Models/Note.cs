namespace CrimeDatabaseProject.Models
{
    // Entity representing a note attached to a crime.
    // Notes allow investigators or users to add commentary or updates.
    public class Note
    {
        // Primary key for the note.
        public int Id { get; set; }

        // Foreign key linking back to the Crime this note belongs to.
        public int CrimeId { get; set; }

        // Navigation property to the parent Crime.
        // Enables EF Core to load the crime when needed.
        public Crime Crime { get; set; }

        // The actual text of the note.
        public string NoteText { get; set; }

        // Date and time when the note was created.
        public DateTime DateCreated { get; set; }
    }
}
