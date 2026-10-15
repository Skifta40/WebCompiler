using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Webcompiler.Models;
using Webcompiler.Repositories;
using Webcompiler.Services;

namespace Webcompiler.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentsRepository _studentsRepository;
        private readonly ICodeExecutionService _executor;

        public HomeController(IStudentsRepository studentsRepository, ICodeExecutionService executor)
        {
            _studentsRepository = studentsRepository;
            _executor = executor;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("Student")) return RedirectToAction(nameof(Editor));
            if (User.IsInRole("Professor")) return RedirectToAction("Dashboard", "Professor");
            return View(new LoginViewModel());
        }

        [Authorize(Roles = "Student")]
        public IActionResult Editor() => View();

        [HttpPost, Authorize(Roles = "Student"), ValidateAntiForgeryToken]
        public async Task<IActionResult> RunCode([FromForm] string code, [FromForm] string language)
        {
            var studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var student = await _studentsRepository.GetStudentByIDAsync(studentId);
            if (student == null || student.Status != StudentStatus.Active)
            {
                await HttpContext.SignOutAsync();
                return Json(new { output = "Your account is not active. Please contact your professor." });
            }

            var result = await _executor.RunAsync(studentId, code, language);
            return Json(new { output = result.Output });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Login() => RedirectToAction(nameof(Index));

        [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // never send the password back to the browser
            IActionResult Retry() => View("Index", new LoginViewModel { Name = model.Name });

            if (!ModelState.IsValid) return Retry();

            // the "Name" field holds the student's email address
            var student = await _studentsRepository.GetStudentByEmailAsync(model.Name);

            if (student == null || !BCrypt.Net.BCrypt.Verify(model.Password, student.Password))
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return Retry();
            }

            if (student.Status != StudentStatus.Active)
            {
                ModelState.AddModelError("", "Your account is suspended. Please contact your professor.");
                return Retry();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, student.StudentID.ToString()),
                new(ClaimTypes.Name, student.Name),
                new(ClaimTypes.Role, "Student")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToAction(nameof(Editor));
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}