using CrimeDatabaseProject.Models;

namespace CrimeDatabaseProject.Services
{
    /// <summary>
    /// Abstraction for crime data operations. Keeps EF Core usage out of controllers,
    /// making them thinner and easier to test. This interface can be mocked in unit tests.
    /// </summary>
    public interface ICrimeService
    {
        /// <summary>
        /// Retrieves a list of crimes, optionally filtered by search text and crime type.
        /// Includes related CrimeType and Notes for richer display.
        /// </summary>
        Task<List<Crime>> GetCrimesAsync(string? searchString, int? crimeTypeId);

        /// <summary>
        /// Retrieves a single crime by its identifier, including its type and notes.
        /// Returns null if not found.
        /// </summary>
        Task<Crime?> GetCrimeByIdAsync(int id);

        /// <summary>
        /// Retrieves all crime types for use in dropdowns or lookups.
        /// </summary>
        Task<List<CrimeType>> GetCrimeTypesAsync();

        /// <summary>
        /// Retrieves audit entries for a given crime, ordered by most recent first.
        /// </summary>
        Task<List<CrimeAudit>> GetAuditsAsync(int crimeId);

        /// <summary>
        /// Adds a note to a crime and persists it. Also records the creation time.
        /// </summary>
        Task AddNoteAsync(int crimeId, string noteText);

        /// <summary>
        /// Creates a new crime record from the view model input.
        /// </summary>
        Task CreateCrimeAsync(CrimeCreateViewModel model);

        /// <summary>
        /// Updates an existing crime and records audit entries for any changed fields.
        /// </summary>
        Task UpdateCrimeAsync(int id, Crime updatedCrime);
    }
}
