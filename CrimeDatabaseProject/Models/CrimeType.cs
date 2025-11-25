namespace CrimeDatabaseProject.Models
{
    // Lookup entity representing the type of crime (e.g. Theft, Assault).
    // This is a small static table referenced by many crimes.
    public class CrimeType
    {
        // Primary key. short chosen because the number of crime types is small,
        // so SMALLINT is efficient in the database.
        public short Id { get; set; }

        // Name of the crime type (e.g. "Burglary").
        public string Name { get; set; }

        // Navigation property linking back to all crimes of this type.
        // One to many relationship: one crime type can be referenced by many crimes.
        public ICollection<Crime> Crimes { get; set; }
    }
}
