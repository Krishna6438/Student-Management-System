using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentRepo _repo;

        public StudentsController(IStudentRepo repo)
        {
            _repo = repo;
        }

        // GET: Students
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 8;

            var result = await _repo.GetPagedAsync(page, pageSize);

            ViewBag.TotalCount = result.Item2;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(result.Item1);
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetAsync(id.Value);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            Console.WriteLine("🔥 POST METHOD HIT");
        
            student.CreatedAt = DateTime.Now;
            student.Status ??= "Active";
        
            await _repo.AddAsync(student);
        
            TempData["SuccessMessage"] = "Student added successfully 🎉";
        
            return RedirectToAction(nameof(Index));
        }
        
        

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetAsync(id.Value);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _repo.UpdateAsync(student);
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetAsync(id.Value);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        // Search Bar
        [HttpGet]
        public async Task<IActionResult> Search(string? query)
        {
            var students = await _repo.SearchAsync(query);
            return PartialView("StudentsTable", students);
        }
    }
}