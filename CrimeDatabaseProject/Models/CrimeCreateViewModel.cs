using CrimeDatabaseProject.Models.Validation;
using System;
using System.ComponentModel.DataAnnotations;

namespace CrimeDatabaseProject.Models
{
    // ViewModel used specifically for creating crimes.
    // Keeps input validation separate from the full Crime entity.
    public class CrimeCreateViewModel
    {
        [Required(ErrorMessage = "Date is required")]
        [PastOrTodayDate] // custom attribute
        public DateTime DateCommitted { get; set; }

        [Required(ErrorMessage = "Victim name is required")]
        [StringLength(100)]
        public string VictimName { get; set; }

        [Required(ErrorMessage = "Crime type is required")]
        // short chosen to match the CrimeType primary key type.
        public short CrimeTypeId { get; set; }

        [Required(ErrorMessage = "Address line 1 is required")]
        public string AddressLine1 { get; set; }

        // Optional second line of address.
        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "County is required")]
        public string County { get; set; }

        [Required(ErrorMessage = "Postcode is required")]
        [StringLength(10)]
        public string Postcode { get; set; }
    }
}
