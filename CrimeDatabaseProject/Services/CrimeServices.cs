using CrimeDatabaseProject.Data;
using CrimeDatabaseProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CrimeDatabaseProject.Services
{
    /// <summary>
    /// Concrete implementation of ICrimeService. Centralises EF Core operations
    /// so controllers remain thin and testable.
    /// </summary>
    public class CrimeService : ICrimeService
    {
        private readonly CrimeContext _context;

        public CrimeService(CrimeContext context)
        {
            _context = context;
        }


        /// <inheritdoc />
        public async Task<List<Crime>> GetCrimesAsync(string? searchString, int? crimeTypeId)
        {
            // Start with crimes including their type and notes for richer display
            var query = _context.Crimes
                .Include(c => c.CrimeType)
                .Include(c => c.Notes)
                .AsQueryable();

            // Apply search filter if provided (case insensitive across several fields)
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                query = query.Where(c =>
                    c.VictimName.ToLower().Contains(searchString) ||
                    c.Postcode.ToLower().Contains(searchString) ||
                    c.AddressLine1.ToLower().Contains(searchString) ||
                    c.AddressLine2.ToLower().Contains(searchString) ||
                    c.County.ToLower().Contains(searchString));
            }

            // Apply crime type filter if provided
            if (crimeTypeId.HasValue)
            {
                query = query.Where(c => c.CrimeTypeId == crimeTypeId.Value);
            }

            // Execute query and return results
            return await query.ToListAsync();
        }


        /// <inheritdoc />
        public async Task<Crime?> GetCrimeByIdAsync(int id)
        {
            // Load a single crime by id, including its type and notes
            return await _context.Crimes
                .Include(c => c.CrimeType)
                .Include(c => c.Notes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        /// <inheritdoc />
        public async Task<List<CrimeType>> GetCrimeTypesAsync()
        {
            // Return all crime types. AsNoTracking improves performance since these are read only.
            return await _context.CrimeTypes.AsNoTracking().ToListAsync();
        }


        /// <inheritdoc />
        public async Task<List<CrimeAudit>> GetAuditsAsync(int crimeId)
        {
            // Return audits for a crime.
            return await _context.CrimeAudits
                .Where(a => a.CrimeId == crimeId)
                .OrderByDescending(a => a.ChangeDate)
                .ToListAsync();
        }


        /// <inheritdoc />
        public async Task AddNoteAsync(int crimeId, string noteText)
        {
            // Create a new note linked to the crime
            var note = new Note
            {
                CrimeId = crimeId,
                NoteText = noteText,
                DateCreated = DateTime.Now
            };

            // Add to context and save
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task CreateCrimeAsync(CrimeCreateViewModel model)
        {
            // Map view model fields into a new Crime entity
            var crime = new Crime
            {
                DateCommitted = model.DateCommitted,
                VictimName = model.VictimName,
                CrimeTypeId = model.CrimeTypeId,
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                County = model.County,
                Postcode = model.Postcode
            };

            // Add to context and save
            _context.Crimes.Add(crime);
            await _context.SaveChangesAsync();

            // If later extended to include an initial note, it can be added here
        }

        /// <inheritdoc />
        public async Task UpdateCrimeAsync(int id, Crime updatedCrime)
        {
            // Load the existing crime from the database
            var existingCrime = await _context.Crimes.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCrime == null) return;

            var audits = new List<CrimeAudit>();

            // Compare each field and record an audit if changed, then update the entity
            if (existingCrime.DateCommitted != updatedCrime.DateCommitted)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "DateCommitted", OldValue = existingCrime.DateCommitted.ToString(), NewValue = updatedCrime.DateCommitted.ToString(), ChangeDate = DateTime.Now });
                existingCrime.DateCommitted = updatedCrime.DateCommitted;
            }

            if (existingCrime.VictimName != updatedCrime.VictimName)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "VictimName", OldValue = existingCrime.VictimName, NewValue = updatedCrime.VictimName, ChangeDate = DateTime.Now });
                existingCrime.VictimName = updatedCrime.VictimName?.Trim();
            }

            if (existingCrime.CrimeTypeId != updatedCrime.CrimeTypeId)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "CrimeType", OldValue = existingCrime.CrimeTypeId.ToString(), NewValue = updatedCrime.CrimeTypeId.ToString(), ChangeDate = DateTime.Now });
                existingCrime.CrimeTypeId = updatedCrime.CrimeTypeId;
            }

            if (existingCrime.AddressLine1 != updatedCrime.AddressLine1)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "AddressLine1", OldValue = existingCrime.AddressLine1, NewValue = updatedCrime.AddressLine1, ChangeDate = DateTime.Now });
                existingCrime.AddressLine1 = updatedCrime.AddressLine1?.Trim();
            }

            if (existingCrime.AddressLine2 != updatedCrime.AddressLine2)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "AddressLine2", OldValue = existingCrime.AddressLine2, NewValue = updatedCrime.AddressLine2, ChangeDate = DateTime.Now });
                existingCrime.AddressLine2 = string.IsNullOrWhiteSpace(updatedCrime.AddressLine2) ? null : updatedCrime.AddressLine2.Trim();
            }

            if (existingCrime.County != updatedCrime.County)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "County", OldValue = existingCrime.County, NewValue = updatedCrime.County, ChangeDate = DateTime.Now });
                existingCrime.County = updatedCrime.County?.Trim();
            }

            if (existingCrime.Postcode != updatedCrime.Postcode)
            {
                audits.Add(new CrimeAudit { CrimeId = id, ChangedField = "Postcode", OldValue = existingCrime.Postcode, NewValue = updatedCrime.Postcode, ChangeDate = DateTime.Now });
                existingCrime.Postcode = updatedCrime.Postcode?.Trim();
            }

            // Add audits if any changes were detected
            if (audits.Any())
            {
                _context.CrimeAudits.AddRange(audits);
            }

            // Save both the updated crime and its audits in one transaction
            await _context.SaveChangesAsync();
        }
    }
}
