using CrimeDatabaseProject.Models;
using CrimeDatabaseProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CrimeDatabaseProject.Controllers
{
    public class CrimesController : Controller
    {
        private readonly ICrimeService _crimeService;

        // Inject the service (registered in Program.cs). Controllers become thin and
        // easier to unit test as ICrimeService can be mocked.
        public CrimesController(ICrimeService crimeService)
        {
            _crimeService = crimeService;
        }

        // GET: Crimes
        public async Task<IActionResult> Index(string searchString, int? crimeTypeId)
        {
            var crimes = await _crimeService.GetCrimesAsync(searchString, crimeTypeId);

            // Populate the select list via the service to keep the controller testable.
            ViewData["CrimeTypeId"] = new SelectList(await _crimeService.GetCrimeTypesAsync(), "Id", "Name");

            return View(crimes);
        }

        // GET: Crimes/Create
        public async Task<IActionResult> Create()
        {
            ViewData["CrimeTypeId"] = new SelectList(await _crimeService.GetCrimeTypesAsync(), "Id", "Name");
            return View();
        }

        // POST: Crimes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrimeCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _crimeService.CreateCrimeAsync(model);
                // Redirect to Index to show the new crime in the list
                return RedirectToAction(nameof(Index));
            }

            ViewData["CrimeTypeId"] = new SelectList(await _crimeService.GetCrimeTypesAsync(), "Id", "Name", model.CrimeTypeId);
            return View(model);
        }

        // GET: Crimes/Details
        public async Task<IActionResult> Details(int id)
        {
            var crime = await _crimeService.GetCrimeByIdAsync(id);

            if (crime == null)
            {
                return NotFound();
            }

            // Load audits separately via the service
            var audits = await _crimeService.GetAuditsAsync(id);
            ViewBag.Audits = audits;

            // Populate for the select in the view (keeps existing view unchanged)
            ViewBag.CrimeTypes = await _crimeService.GetCrimeTypesAsync();

            return View(crime);
        }

        // POST: Crimes/AddNote
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNote(int crimeId, string noteText)
        {
            if (string.IsNullOrWhiteSpace(noteText))
            {
                return RedirectToAction("Details", new { id = crimeId });
            }

            await _crimeService.AddNoteAsync(crimeId, noteText);

            return RedirectToAction("Details", new { id = crimeId });
        }

        // POST: Crimes/Details (update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(int id, Crime updatedCrime)
        {
            if (id != updatedCrime.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _crimeService.UpdateCrimeAsync(id, updatedCrime);
                // More user friendly to redirect to self and see updated data
                return RedirectToAction(nameof(Details), new { id = updatedCrime.Id });
            }

            ViewBag.CrimeTypes = await _crimeService.GetCrimeTypesAsync();
            return View(updatedCrime);
        }
    }
}