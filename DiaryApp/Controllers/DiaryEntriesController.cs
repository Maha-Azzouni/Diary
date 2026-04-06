using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
    public class DiaryEntriesController : Controller
    {
        private readonly ApplicationDBContext _db;
        public DiaryEntriesController(ApplicationDBContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<DiaryEntry> entries = _db.DiaryEntries.ToList();
            return View(entries);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DiaryEntry obj)
        {
            //server-side validation to ensure that the title of the diary entry is at least 3 characters long. If the title is too short, an error message is added to the ModelState and the view is returned with the current object to display the error.
            if (obj != null && obj.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title too short");
            }

            if (ModelState.IsValid)
            {
                _db.DiaryEntries.Add(obj); //Add the new diary entry to the database context
                _db.SaveChanges(); // Save the changes to the database
                return RedirectToAction("Index");
            }

            return View(obj);

        }

        [HttpGet]
        public IActionResult Edit(int? Id)
        { 
            if(Id == null || Id == 0)
            {
                return NotFound();
            }

            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(Id);
            if (diaryEntry == null)
            {
                return NotFound();
            }

            return View(diaryEntry);

        }

        [HttpPost]
        public IActionResult Edit(DiaryEntry obj)
        {
            //server-side validation to ensure that the title of the diary entry is at least 3 characters long. If the title is too short, an error message is added to the ModelState and the view is returned with the current object to display the error.
            if (obj != null && obj.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title too short");
            }

            if (ModelState.IsValid)
            {
                _db.DiaryEntries.Update(obj); //Update the new diary entry in the database context
                _db.SaveChanges(); // Save the changes to the database
                return RedirectToAction("Index");
            }

            return View(obj);

        }

        [HttpGet]
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }

            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(Id);
            if (diaryEntry == null)
            {
                return NotFound();
            }

            return View(diaryEntry);

        }

        [HttpPost]
        public IActionResult Delete(DiaryEntry obj)
        {
            _db.DiaryEntries.Remove(obj); //Remove the new diary entry from the database context
            _db.SaveChanges(); // Save the changes to the database
            return RedirectToAction("Index");
        }

    }
}
