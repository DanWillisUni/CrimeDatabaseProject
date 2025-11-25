using CrimeDatabaseProject.Data;
using CrimeDatabaseProject.Models;
using CrimeDatabaseProject.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace CrimeDatabaseProject.Tests
{
    public class CrimeServiceTests
    {
        private static CrimeContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<CrimeContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new CrimeContext(options);
        }

        [Fact]
        public async Task CreateCrimeAsync_CreatesCrime()
        {
            var dbName = Guid.NewGuid().ToString();
            using var context = CreateContext(dbName);

            // Seed a CrimeType required by the Crime FK
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var model = new CrimeCreateViewModel
            {
                DateCommitted = new DateTime(2025, 1, 1),
                VictimName = "Fictitious Victim",
                CrimeTypeId = 1,
                AddressLine1 = "10 Test St",
                AddressLine2 = "Apt 1",
                County = "Testshire",
                Postcode = "TS1 1TT"
            };

            await service.CreateCrimeAsync(model);

            var created = context.Crimes.Include(c => c.CrimeType).ToList();
            Assert.Single(created);

            var crime = created.First();
            Assert.Equal(model.VictimName, crime.VictimName);
            Assert.Equal(model.CrimeTypeId, crime.CrimeTypeId);
            Assert.Equal(model.AddressLine1, crime.AddressLine1);
            Assert.Equal(model.County, crime.County);
            Assert.Equal(model.Postcode, crime.Postcode);
        }
        [Fact]
        public async Task GetCrimesAsync_FiltersByVictimName()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" });
            context.Crimes.Add(new Crime { Id = 2, VictimName = "Bob", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "BB2" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var results = await service.GetCrimesAsync("Alice", null);

            Assert.Single(results);
            Assert.Equal("Alice", results.First().VictimName);
        }

        [Fact]
        public async Task GetCrimesAsync_FiltersByPostcode()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" });
            context.Crimes.Add(new Crime { Id = 2, VictimName = "Bob", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "BB2" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var results = await service.GetCrimesAsync("BB2", null);

            Assert.Single(results);
            Assert.Equal("Bob", results.First().VictimName);
        }

        [Fact]
        public async Task GetCrimesAsync_FiltersByAddressLine1()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Main Street", County = "County", Postcode = "AA1" });
            context.Crimes.Add(new Crime { Id = 2, VictimName = "Bob", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "High Road", County = "County", Postcode = "BB2" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var results = await service.GetCrimesAsync("High Road", null);

            Assert.Single(results);
            Assert.Equal("Bob", results.First().VictimName);
        }

        [Fact]
        public async Task GetCrimesAsync_FiltersByAddressLine2()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", AddressLine2 = "Town Centre", County = "County", Postcode = "AA1" });
            context.Crimes.Add(new Crime { Id = 2, VictimName = "Bob", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", AddressLine2 = "Village Green", County = "County", Postcode = "BB2" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var results = await service.GetCrimesAsync("Village Green", null);

            Assert.Single(results);
            Assert.Equal("Bob", results.First().VictimName);
        }

        [Fact]
        public async Task GetCrimesAsync_FiltersByCounty()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "Norfolk", Postcode = "AA1" });
            context.Crimes.Add(new Crime { Id = 2, VictimName = "Bob", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "Suffolk", Postcode = "BB2" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var results = await service.GetCrimesAsync("Suffolk", null);

            Assert.Single(results);
            Assert.Equal("Bob", results.First().VictimName);
        }
        [Fact]
        public async Task GetCrimeByIdAsync_ReturnsCrimeWithNotes()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            var crime = new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" };
            context.Crimes.Add(crime);
            context.Notes.Add(new Note { Id = 1, CrimeId = 1, NoteText = "Test note", DateCreated = DateTime.Now });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var result = await service.GetCrimeByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Alice", result.VictimName);
            Assert.Single(result.Notes);
        }
        [Fact]
        public async Task GetCrimeTypesAsync_ReturnsAllTypes()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.AddRange(
                new CrimeType { Id = 1, Name = "Burglary" },
                new CrimeType { Id = 2, Name = "Fraud" }
            );
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var types = await service.GetCrimeTypesAsync();

            Assert.Equal(2, types.Count);
        }
        [Fact]
        public async Task GetAuditsAsync_ReturnsAuditsOrderedByDate()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" });
            context.CrimeAudits.Add(new CrimeAudit { Id = 1, CrimeId = 1, ChangedField = "VictimName", OldValue = "A", NewValue = "Alice", ChangeDate = DateTime.Now.AddMinutes(-10) });
            context.CrimeAudits.Add(new CrimeAudit { Id = 2, CrimeId = 1, ChangedField = "VictimName", OldValue = "Alice", NewValue = "Alice Smith", ChangeDate = DateTime.Now });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var audits = await service.GetAuditsAsync(1);

            Assert.Equal(2, audits.Count);
            Assert.True(audits.First().ChangeDate > audits.Last().ChangeDate); // newest first
        }
        [Fact]
        public async Task AddNoteAsync_AddsNoteToCrime()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.Crimes.Add(new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" });
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            await service.AddNoteAsync(1, "New note");

            var notes = context.Notes.Where(n => n.CrimeId == 1).ToList();
            Assert.Single(notes);
            Assert.Equal("New note", notes.First().NoteText);
        }
        [Fact]
        public async Task UpdateCrimeAsync_UpdatesFieldsAndCreatesAudit()
        {
            using var context = CreateContext(Guid.NewGuid().ToString());
            context.CrimeTypes.Add(new CrimeType { Id = 1, Name = "Burglary" });
            var crime = new Crime { Id = 1, VictimName = "Alice", CrimeTypeId = 1, DateCommitted = DateTime.Now, AddressLine1 = "Street", County = "County", Postcode = "AA1" };
            context.Crimes.Add(crime);
            await context.SaveChangesAsync();

            var service = new CrimeService(context);

            var updated = new Crime { Id = 1, VictimName = "Alice Smith", CrimeTypeId = 1, DateCommitted = crime.DateCommitted, AddressLine1 = "Street", County = "County", Postcode = "AA1" };

            await service.UpdateCrimeAsync(1, updated);

            var savedCrime = context.Crimes.First();
            Assert.Equal("Alice Smith", savedCrime.VictimName);

            var audits = context.CrimeAudits.Where(a => a.CrimeId == 1).ToList();
            Assert.Single(audits);
            Assert.Equal("VictimName", audits.First().ChangedField);
        }
    }
}