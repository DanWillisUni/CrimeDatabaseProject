using System.ComponentModel.DataAnnotations;

namespace CrimeDatabaseProject.Models.Validation
{
    public class PastOrTodayDateAttribute : ValidationAttribute
    {
        public PastOrTodayDateAttribute()
        {
            ErrorMessage = "Date must be today or in the past.";
        }

        public override bool IsValid(object value)
        {
            if (value == null) return true; // let [Required] handle nulls

            if (value is DateTime date)
            {
                // Allow any date up to and including today
                return date.Date <= DateTime.Today;
            }

            return false;
        }
    }

}
