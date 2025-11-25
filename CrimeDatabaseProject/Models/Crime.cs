using CrimeDatabaseProject.Models.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CrimeDatabaseProject.Models
{
    // Entity representing a crime record in the system.
    // This is the central entity that ties together crime details, its type, and related notes.
    public class Crime
    {
        // Primary key. int chosen because crimes can grow large in number,
        // and int provides plenty of range for identity values.
        public int Id { get; set; }

        [Required(ErrorMessage = "Date is required")]
        // DateTime chosen to capture both date and time of the crime.
        [PastOrTodayDate] // custom attribute
        public DateTime DateCommitted { get; set; }

        [Required(ErrorMessage = "Victim name is required")]
        [StringLength(100)]
        // string chosen for free form text names.
        // Limited to 100 characters to keep data consistent and avoid overly long entries.
        public string VictimName { get; set; }

        [Required(ErrorMessage = "Crime type is required")]
        // Foreign key to CrimeType. short chosen because the lookup table of crime types is small,
        // so a SMALLINT in the database is efficient.
        public short CrimeTypeId { get; set; }
        // I have chosen to split the address into multiple fields for better data structure and querying.
        // This allows for more precise searches and reporting based on different address components.

        [Required(ErrorMessage = "Address line 1 is required")]
        // string chosen for address line 1 as free form text.
        public string AddressLine1 { get; set; }

        // Optional second line of address. Nullable string allows it to be omitted.
        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "County is required")]
        // string chosen for county name. Required to ensure geographic context is always present.
        public string County { get; set; }

        [Required(ErrorMessage = "Postcode is required")]
        [StringLength(10)]
        // string chosen for postcode because UK postcodes are alphanumeric and short.
        // Limited to 10 characters to cover all formats.
        public string Postcode { get; set; }

        [ValidateNever]
        // Navigation property linking to the CrimeType entity.
        // This allows EF Core to load the related crime type when needed.
        // Marked ValidateNever because MVC model binding only validates the FK (CrimeTypeId).
        public CrimeType CrimeType { get; set; }

        [ValidateNever]
        // Navigation property linking to related notes.
        // ICollection chosen to support one to many relationship: one crime can have many notes.
        // Initialized to an empty list to avoid null reference issues in views/controllers.
        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}