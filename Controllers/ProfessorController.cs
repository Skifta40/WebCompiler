using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Webcompiler.Models;
using Webcompiler.Repositories;
using Webcompiler.Services;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Webcompiler.Controllers
{
    [Authorize(Roles = "Professor")]
    public class ProfessorController : Controller
    {
        private readonly IProfessorsRepository _professors;
        private readonly IStudentsRepository _students;
        private readonly ICodeRepository _code;
        private readonly ICodeExecutionService _exec;
        private readonly IAssessmentsRepository _assessments;



        public ProfessorController(
            IProfessorsRepository professors,
            IStudentsRepository students,
            ICodeRepository code,
            ICodeExecutionService exec,
            IAssessmentsRepository assessments)
        {
            _professors = professors;
            _students = students;
            _code = code;
            _exec = exec;
            _assessments = assessments;
        }

        private int ProfessorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        private async Task SignInProfessorAsync(Professor prof)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, prof.ProfessorID.ToString()),
                new(ClaimTypes.Name, prof.Name),
                new(ClaimTypes.Role, "Professor")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        [AllowAnonymous, HttpGet]
        public IActionResult Login()
        {
            if (User.IsInRole("Professor")) return RedirectToAction(nameof(Dashboard));
            return View(new LoginViewModel());
        }

        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var prof = await _professors.GetByNameAsync(model.Name);
            if (prof == null || !BCrypt.Net.BCrypt.Verify(model.Password, prof.Password))
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(new LoginViewModel { Name = model.Name });
            }

            await SignInProfessorAsync(prof);

            return RedirectToAction(nameof(Dashboard));
        }

        [AllowAnonymous, HttpGet]
        public IActionResult SignUp()
        {
            if (User.IsInRole("Professor")) return RedirectToAction(nameof(Dashboard));
            return View(new ProfessorSignUpViewModel());
        }

        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("auth")]
        public async Task<IActionResult> SignUp(ProfessorSignUpViewModel model)
        {
            // never send passwords back to the browser
            IActionResult Retry() => View(new ProfessorSignUpViewModel { Name = model.Name });

            if (!ModelState.IsValid) return Retry();

            var name = model.Name.Trim();
            if (await _professors.GetByNameAsync(name) != null)
            {
                ModelState.AddModelError(nameof(model.Name), "That username is already taken.");
                return Retry();
            }

            var professor = new Professor
            {
                Name = name,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _professors.AddAsync(professor);
                await _professors.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(model.Name), "That username is already taken.");
                return Retry();
            }

            await SignInProfessorAsync(professor);
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(string? search, StudentStatus? status)
        {
            var professor = await _professors.GetByIdAsync(ProfessorId);
            if (professor == null)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction(nameof(Login));
            }

            var all = await _students.GetStudentsByProfessorAsync(ProfessorId);
            var filtered = await _students.GetStudentsByProfessorAsync(ProfessorId, search, status);
            var stats = await _code.GetRunStatsByStudentAsync(filtered.Select(s => s.StudentID));
            var assessmentStats = await _assessments.GetStudentStatsAsync(ProfessorId, filtered);

            var cards = filtered.Select(s =>
            {
                stats.TryGetValue(s.StudentID, out var st);
                assessmentStats.TryGetValue(s.StudentID, out var ast);
                return new StudentCardViewModel
                {
                    Student = s,
                    TotalRuns = st?.TotalRuns ?? 0,
                    SuccessRatePercent = st is { TotalRuns: > 0 }
                        ? (int)Math.Round(100.0 * st.SuccessfulRuns / st.TotalRuns) : 0,
                    LastRunAt = st?.LastRunAt,

                    AssignedCount = ast?.Assigned ?? 0,
                    SubmittedCount = ast?.Submitted ?? 0,
                    ProgressPercent = ast is { Assigned: > 0 }
                        ? (int)Math.Round(100.0 * ast.Submitted / ast.Assigned) : 0,
                    AvgScorePercent = ast?.AvgPercent is double avg ? (int?)Math.Round(avg) : null,
                    TestsTaken = ast?.TestsTaken ?? 0
                };
            }).ToList();

            return View(new ProfessorDashboardViewModel
            {
                ProfessorName = professor.Name,
                Students = cards,
                TotalEnrolled = all.Count,
                ActiveCount = all.Count(s => s.Status == StudentStatus.Active),
                SuspendedCount = all.Count(s => s.Status == StudentStatus.Suspended),
                Cluster = await _exec.GetClusterStatusAsync(),
                Search = search,
                StatusFilter = status
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(EnrollStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Dashboard));
            }

            var email = model.Email.Trim().ToLowerInvariant();
            if (await _students.GetStudentByEmailAsync(email) != null)
            {
                TempData["Error"] = "A student with that email already exists.";
                return RedirectToAction(nameof(Dashboard));
            }

            await _students.AddStudentAsync(new Students
            {
                Name = model.Name.Trim(),
                Email = email,
                Course = model.Course.Trim(),
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Status = StudentStatus.Active,
                ProfessorID = ProfessorId,
                CreatedAt = DateTime.UtcNow
            });
            await _students.SaveChangesAsync();

            TempData["Success"] = $"{model.Name.Trim()} was enrolled.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Suspend(int id) => SetStatus(id, StudentStatus.Suspended);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Reactivate(int id) => SetStatus(id, StudentStatus.Active);

        private async Task<IActionResult> SetStatus(int id, StudentStatus status)
        {
            var student = await _students.GetStudentForProfessorAsync(id, ProfessorId);
            if (student == null) return NotFound();

            student.Status = status;
            await _students.SaveChangesAsync();

            TempData["Success"] = status == StudentStatus.Suspended
                ? $"{student.Name} was suspended."
                : $"{student.Name} was reactivated.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> Student(int id)
        {
            var student = await _students.GetStudentForProfessorAsync(id, ProfessorId);
            if (student == null) return NotFound();

            var stats = (await _code.GetRunStatsByStudentAsync(new[] { id })).GetValueOrDefault(id)
                        ?? new StudentRunStats(0, 0, null);
            var runs = await _code.GetRecentRunsByStudentAsync(id, 50);

            return View(new StudentDetailsViewModel { Student = student, Stats = stats, Runs = runs });
        }
    }
}