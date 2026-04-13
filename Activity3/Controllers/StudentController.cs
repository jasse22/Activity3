using Activity3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Activity3.Controllers
{
    public class StudentController : Controller
    {
        // Temporary in-memory list (acts like a database for this activity)
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, FullName = "Maria Santos",   Email = "maria@example.com", Course = "BSIT", Age = 20 },
            new Student { Id = 2, FullName = "Juan dela Cruz", Email = "juan@example.com",  Course = "BSCS", Age = 22 },
            new Student { Id = 3, FullName = "Ana Reyes",      Email = "ana@example.com",   Course = "BSECE", Age = 19 },
        };

        private static int _nextId = 4;

        // GET: /Student/Form
        public IActionResult Form()
        {
            return View(new Student());
        }

        // POST: /Student/Form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Form(Student student)
        {
            if (ModelState.IsValid)
            {
                student.Id = _nextId++;
                _students.Add(student);
                TempData["SuccessMessage"] = $"Student \"{student.FullName}\" has been successfully added!";
                return RedirectToAction("Table");
            }
            return View(student);
        }

        // GET: /Student/Table
        public IActionResult Table()
        {
            return View(_students);
        }

        // POST: /Student/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _students.Remove(student);
                TempData["SuccessMessage"] = $"Student \"{student.FullName}\" has been removed.";
            }
            return RedirectToAction("Table");
        }
    }
}