using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Webcompiler.Models;
using Webcompiler.Repositories;

namespace Webcompiler.Controllers
{
    [Authorize(Roles = "Professor")]
    public class AssessmentsController : Controller
    {
        private readonly IAssessmentsRepository _assessments;
        private readonly IStudentsRepository _students;

        public AssessmentsController(IAssessmentsRepository assessments, IStudentsRepository students)
        {
            _assessments = assessments;
            _students = students;
        }

        private int ProfessorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private static bool SameCourse(string a, string b) =>
            string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        private async Task<List<string>> CoursesAsync(string? alwaysInclude = null)
        {
            var courses = await _students.GetCoursesByProfessorAsync(ProfessorId);
            if (!string.IsNullOrEmpty(alwaysInclude) && !courses.Contains(alwaysInclude))
                courses.Add(alwaysInclude);
            return courses;
        }

        [HttpGet]
        public async Task<IActionResult> Index(AssessmentType type = AssessmentType.Assignment)
        {
            var summaries = await _assessments.GetSummariesAsync(ProfessorId, type);
            var students = await _students.GetStudentsByProfessorAsync(ProfessorId);

            return View(new AssessmentListViewModel
            {
                Type = type,
                Rows = summaries.Select(s => new AssessmentRowViewModel
                {
                    Assessment = s.Assessment,
                    StudentCount = students.Count(st => SameCourse(st.Course, s.Assessment.Course)),
                    SubmittedCount = s.SubmittedCount,
                    GradedCount = s.GradedCount
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create(AssessmentType type = AssessmentType.Assignment)
        {
            return View("Form", new AssessmentFormViewModel
            {
                Type = type,
                AvailableCourses = await CoursesAsync()
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AssessmentFormViewModel model)
        {
            model.AvailableCourses = await CoursesAsync();

            if (!ModelState.IsValid) return View("Form", model);

            if (!model.AvailableCourses.Contains(model.Course))
            {
                ModelState.AddModelError(nameof(model.Course), "Choose one of your courses.");
                return View("Form", model);
            }

            await _assessments.AddAsync(new Assessment
            {
                ProfessorID = ProfessorId,
                Type = model.Type,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Course = model.Course,
                MaxScore = model.MaxScore,
                DueAt = model.DueAt?.ToUniversalTime(),
                CreatedAt = DateTime.UtcNow
            });
            await _assessments.SaveChangesAsync();

            TempData["Success"] = $"\"{model.Title.Trim()}\" was created.";
            return RedirectToAction(nameof(Index), new { type = model.Type });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var a = await _assessments.GetForProfessorAsync(id, ProfessorId);
            if (a == null) return NotFound();

            return View("Form", new AssessmentFormViewModel
            {
                AssessmentID = a.AssessmentID,
                Type = a.Type,
                Title = a.Title,
                Description = a.Description,
                Course = a.Course,
                MaxScore = a.MaxScore,
                DueAt = a.DueAt?.ToLocalTime(),
                Locked = await _assessments.HasSubmissionsAsync(id),
                AvailableCourses = await CoursesAsync(a.Course)
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AssessmentFormViewModel model)
        {
            if (model.AssessmentID is not int id) return BadRequest();

            var a = await _assessments.GetForProfessorAsync(id, ProfessorId);
            if (a == null) return NotFound();

            var locked = await _assessments.HasSubmissionsAsync(id);
            model.Locked = locked;
            model.Type = a.Type;
            model.AvailableCourses = await CoursesAsync(a.Course);

            if (!ModelState.IsValid) return View("Form", model);

            a.Title = model.Title.Trim();
            a.Description = model.Description.Trim();
            a.DueAt = model.DueAt?.ToUniversalTime();

            // course and max score can't change once students have submitted
            if (!locked)
            {
                a.Course = model.Course;
                a.MaxScore = model.MaxScore;
            }

            await _assessments.SaveChangesAsync();

            TempData["Success"] = $"\"{a.Title}\" was updated.";
            return RedirectToAction(nameof(Index), new { type = a.Type });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var a = await _assessments.GetForProfessorAsync(id, ProfessorId);
            if (a == null) return NotFound();

            var type = a.Type;
            var title = a.Title;
            _assessments.Remove(a);   // submissions are deleted with it
            await _assessments.SaveChangesAsync();

            TempData["Success"] = $"\"{title}\" was deleted.";
            return RedirectToAction(nameof(Index), new { type });
        }

        [HttpGet]
        public async Task<IActionResult> Submissions(int id)
        {
            var a = await _assessments.GetForProfessorAsync(id, ProfessorId);
            if (a == null) return NotFound();

            var students = (await _students.GetStudentsByProfessorAsync(ProfessorId))
                .Where(s => SameCourse(s.Course, a.Course))
                .ToList();
            var submissions = (await _assessments.GetSubmissionsAsync(id)).ToDictionary(s => s.StudentID);

            return View(new SubmissionsViewModel
            {
                Assessment = a,
                Rows = students.Select(s => new SubmissionRowViewModel
                {
                    Student = s,
                    Submission = submissions.GetValueOrDefault(s.StudentID)
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> Grade(int id)
        {
            var submission = await _assessments.GetSubmissionForProfessorAsync(id, ProfessorId);
            if (submission == null) return NotFound();
            return View(submission);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Grade(int id, int? score, string? feedback)
        {
            var submission = await _assessments.GetSubmissionForProfessorAsync(id, ProfessorId);
            if (submission == null) return NotFound();

            var max = submission.Assessment!.MaxScore;
            if (score is null || score < 0 || score > max)
            {
                TempData["Error"] = $"Score must be a whole number between 0 and {max}.";
                return RedirectToAction(nameof(Grade), new { id });
            }
            if (feedback is { Length: > 2000 })
            {
                TempData["Error"] = "Feedback can be at most 2000 characters.";
                return RedirectToAction(nameof(Grade), new { id });
            }

            submission.Score = score;
            submission.Feedback = string.IsNullOrWhiteSpace(feedback) ? null : feedback.Trim();
            submission.GradedAt = DateTime.UtcNow;
            await _assessments.SaveChangesAsync();

            TempData["Success"] = $"Grade saved for {submission.Student!.Name}.";
            return RedirectToAction(nameof(Submissions), new { id = submission.AssessmentID });
        }
    }
}