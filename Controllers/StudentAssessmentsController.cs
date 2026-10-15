using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webcompiler.Models;
using Webcompiler.Repositories;

namespace Webcompiler.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentAssessmentsController : Controller
    {
        private const int MaxCodeChars = 50_000;

        private readonly IAssessmentsRepository _assessments;
        private readonly IStudentsRepository _students;

        public StudentAssessmentsController(IAssessmentsRepository assessments, IStudentsRepository students)
        {
            _assessments = assessments;
            _students = students;
        }

        private int StudentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // null = account missing or suspended (the user has been signed out)
        private async Task<Students?> ActiveStudentAsync()
        {
            var student = await _students.GetStudentByIDAsync(StudentId);
            if (student == null || student.Status != StudentStatus.Active)
            {
                await HttpContext.SignOutAsync();
                return null;
            }
            return student;
        }

        [HttpGet]
        public async Task<IActionResult> Index(AssessmentType type = AssessmentType.Assignment)
        {
            var student = await ActiveStudentAsync();
            if (student == null) return RedirectToAction("Index", "Home");

            return View(new StudentAssessmentListViewModel
            {
                Type = type,
                Items = await _assessments.GetForStudentAsync(student, type)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Work(int id)
        {
            var student = await ActiveStudentAsync();
            if (student == null) return RedirectToAction("Index", "Home");

            var assessment = await _assessments.GetAssessmentForStudentAsync(id, student);
            if (assessment == null) return NotFound();

            var submission = await _assessments.GetStudentSubmissionAsync(id, student.StudentID);

            return View(new StudentWorkViewModel
            {
                Assessment = assessment,
                Submission = submission,
                Code = submission?.Code ?? "",
                Language = submission?.Language ?? "python"
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id, string? code, string? language)
        {
            var student = await ActiveStudentAsync();
            if (student == null) return RedirectToAction("Index", "Home");

            var assessment = await _assessments.GetAssessmentForStudentAsync(id, student);
            if (assessment == null) return NotFound();

            var existing = await _assessments.GetStudentSubmissionAsync(id, student.StudentID);
            if (existing?.Score != null)
            {
                TempData["Error"] = "This submission has already been graded and can't be changed.";
                return RedirectToAction(nameof(Work), new { id });
            }

            language = (language ?? "").Trim().ToLowerInvariant();

            string? error = null;
            if (language != "python" && language != "csharp") error = "Choose a language.";
            else if (string.IsNullOrWhiteSpace(code)) error = "Write some code before submitting.";
            else if (code.Length > MaxCodeChars) error = "Your code is too long (limit 50,000 characters).";

            if (error != null)
            {
                // show the page again with their code intact, instead of losing it
                return View("Work", new StudentWorkViewModel
                {
                    Assessment = assessment,
                    Submission = existing,
                    Code = code ?? "",
                    Language = language == "csharp" ? "csharp" : "python",
                    Error = error
                });
            }

            var isNew = existing == null;
            if (isNew)
            {
                await _assessments.AddSubmissionAsync(new AssessmentSubmission
                {
                    AssessmentID = id,
                    StudentID = student.StudentID,
                    Language = language,
                    Code = code!,
                    SubmittedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing!.Language = language;
                existing.Code = code!;
                existing.SubmittedAt = DateTime.UtcNow;
            }

            try
            {
                await _assessments.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Your submission could not be saved. Please try again.";
                return RedirectToAction(nameof(Work), new { id });
            }

            TempData["Success"] = isNew
                ? "Submitted! Your professor will grade it."
                : "Resubmitted. You can keep editing until it is graded.";
            return RedirectToAction(nameof(Work), new { id });
        }
    }
}