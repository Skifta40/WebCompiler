using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Webcompiler.Models;
using Webcompiler.Models.YourApp.Models;
using Webcompiler.Repositories;
using BCrypt.Net;

namespace Webcompiler.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentsRepository _studentsRepository;
        public HomeController(IStudentsRepository studentsRepository)
        {
            _studentsRepository = studentsRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(model.Name);

            if (existingStudent == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View(model); // Keep the user on the Login page
            }

            if (!BCrypt.Net.BCrypt.Verify(model.Password, existingStudent.Password))
            {
                ModelState.AddModelError("", "Invalid password.");
                return View(model);
            }

            // If successful, redirect to a Dashboard or Index
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(string name, string password)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Name and password are required.");
                return View("Index");
            }

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(name);

            if (existingStudent != null)
            {
                ModelState.AddModelError("", "A student with that name already exists.");
                return View("Index");
            }

            var student = new Students // Cleaned the namespace reference
            {
                Name = name,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            await _studentsRepository.AddStudentAsync(student);
            await _studentsRepository.SaveChangesAsync();
            return RedirectToAction("Login");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
