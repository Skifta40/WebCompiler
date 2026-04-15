using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Webcompiler.Models;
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

        public IActionResult Index(Students student)
        {
            return View(student);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(model.Name);

            if (existingStudent == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View("Index", model);
            }

            if (!BCrypt.Net.BCrypt.Verify(model.Password, existingStudent.Password))
            {
                ModelState.AddModelError("", "Invalid password.");
                return View("Index",model);
            }

            var section = new SectionViewModel
            {
                SectionName = "Student Dashboard"
            };

            var IndexViewModel = new IndexViewModel
            {
                students = [existingStudent],
                sections = new List<SectionViewModel> { section },
                containerData = new List<ContainerData>(),
                codeExecData = new List<CodeExecData>(),
                loginData = new List<LoginViewModel> { model },
                adminData = new List<AdminModel>()
            };

            return View("Index", IndexViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(string name, string password, LoginViewModel model)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Name and password are required.");
                return View("Index",model);
            }

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(name);

            if (existingStudent != null)
            {
                ModelState.AddModelError("", "A student with that name already exists.");
                return View("Index", model);
            }

            var student = new Students 
            {
                Name = name,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            await _studentsRepository.AddStudentAsync(student);
            await _studentsRepository.SaveChangesAsync();

            return View("Index");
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
