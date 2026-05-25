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

        public string section;


        public HomeController(IStudentsRepository studentsRepository)
        {
            _studentsRepository = studentsRepository;
        }


        IndexViewModel CreateEmptyIndexModel(LoginViewModel loginData) => new IndexViewModel
        {
            login = loginData,
            student = new Students(),
            section = "Login"
        };


        public IActionResult Index()
        {
            var model = new IndexViewModel
            {
                student = new Students(), 
                login = new LoginViewModel(),
                section = "Login"
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RunCode([FromForm] string code, [FromForm] string language)
        {
            var executor = new StudentController();
            try
            {
                string result = await executor.ExecuteCode(code, language);
                return Json(new { output = result });
            }
            catch (Exception ex)
            {
                return Json(new { output = "System Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CleanupContainers()
        {
            var executor = new StudentController();
            await executor.CleanupAllContainers();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var executor = new StudentController();
            await executor.CleanupAllContainers(); 
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", CreateEmptyIndexModel(model));

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(model.Name);

            if (existingStudent == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View("Index", CreateEmptyIndexModel(model));
            }

            if (!BCrypt.Net.BCrypt.Verify(model.Password, existingStudent.Password))
            {
                ModelState.AddModelError("", "Invalid password.");
                return View("Index", CreateEmptyIndexModel(model));
            }

            section = "Editor";

            var SuccessModel = new IndexViewModel
            {
                student = existingStudent,
                section = section,
                containerData = null,
                execData = null,
                login = model,
                admin = null
            };

            return View("Index", SuccessModel);
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(string name, string password, LoginViewModel model)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Name and password are required.");
                return View("Index",CreateEmptyIndexModel(model));
            }

            var existingStudent = await _studentsRepository.GetStudentByNameAsync(name);

            if (existingStudent != null)
            {
                ModelState.AddModelError("", "A student with that name already exists.");
                return View("Index", CreateEmptyIndexModel(model));
            }

            var student = new Students 
            {
                Name = name,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            await _studentsRepository.AddStudentAsync(student);
            await _studentsRepository.SaveChangesAsync();

            return RedirectToAction("Index");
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
