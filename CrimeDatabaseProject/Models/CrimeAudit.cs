namespace CrimeDatabaseProject.Models
{
    // Entity representing an audit trail entry.
    // Each record captures a change made to a crime, allowing full traceability.
    public class CrimeAudit
    {
        // Primary key for the audit entry.
        public int Id { get; set; }

        // Foreign key linking back to the Crime being audited.
        public int CrimeId { get; set; }

        // Name of the field that was changed (e.g. "VictimName").
        public string ChangedField { get; set; }

        // Previous value of the field. Nullable because some fields may not have had a value before.
        public string? OldValue { get; set; }

        // New value of the field after the change.
        public string NewValue { get; set; }

        // Date and time when the change was made.
        public DateTime ChangeDate { get; set; }
    }
}
