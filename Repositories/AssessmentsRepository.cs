using Microsoft.EntityFrameworkCore;
using Webcompiler.Data;
using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public class AssessmentsRepository : IAssessmentsRepository
    {
        private readonly AppDbContext _context;
        public AssessmentsRepository(AppDbContext context) => _context = context;

        public async Task<List<AssessmentSummary>> GetSummariesAsync(int professorId, AssessmentType type)
        {
            var rows = await _context.Assessments.AsNoTracking()
                .Where(a => a.ProfessorID == professorId && a.Type == type)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    Assessment = a,
                    Submitted = a.Submissions.Count,
                    Graded = a.Submissions.Count(s => s.Score != null)
                })
                .ToListAsync();

            return rows.Select(r => new AssessmentSummary(r.Assessment, r.Submitted, r.Graded)).ToList();
        }

        public Task<Assessment?> GetForProfessorAsync(int assessmentId, int professorId) =>
            _context.Assessments.FirstOrDefaultAsync(a => a.AssessmentID == assessmentId && a.ProfessorID == professorId);

        public Task<bool> HasSubmissionsAsync(int assessmentId) =>
            _context.AssessmentSubmissions.AnyAsync(s => s.AssessmentID == assessmentId);

        public Task<List<AssessmentSubmission>> GetSubmissionsAsync(int assessmentId) =>
            _context.AssessmentSubmissions.AsNoTracking()
                .Where(s => s.AssessmentID == assessmentId)
                .ToListAsync();

        public Task<AssessmentSubmission?> GetSubmissionForProfessorAsync(int submissionId, int professorId) =>
            _context.AssessmentSubmissions
                .Include(s => s.Assessment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionID == submissionId && s.Assessment!.ProfessorID == professorId);

        // Assessments from the student's own professor, for the student's own course
        public async Task<List<StudentAssessmentItem>> GetForStudentAsync(Students student, AssessmentType type)
        {
            if (student.ProfessorID == null) return new();
            var course = student.Course.ToLower();

            var assessments = await _context.Assessments.AsNoTracking()
                .Where(a => a.Type == type && a.ProfessorID == student.ProfessorID && a.Course.ToLower() == course)
                .OrderBy(a => a.DueAt == null)          // no due date goes last
                .ThenBy(a => a.DueAt)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();

            var ids = assessments.Select(a => a.AssessmentID).ToList();
            var submissions = await _context.AssessmentSubmissions.AsNoTracking()
                .Where(s => s.StudentID == student.StudentID && ids.Contains(s.AssessmentID))
                .ToDictionaryAsync(s => s.AssessmentID);

            return assessments
                .Select(a => new StudentAssessmentItem(a, submissions.GetValueOrDefault(a.AssessmentID)))
                .ToList();
        }

        public Task<Assessment?> GetAssessmentForStudentAsync(int assessmentId, Students student)
        {
            var course = student.Course.ToLower();
            return _context.Assessments.AsNoTracking().FirstOrDefaultAsync(a =>
                a.AssessmentID == assessmentId
                && a.ProfessorID == student.ProfessorID
                && a.Course.ToLower() == course);
        }

        // tracked on purpose, so the controller can update it
        public Task<AssessmentSubmission?> GetStudentSubmissionAsync(int assessmentId, int studentId) =>
            _context.AssessmentSubmissions.FirstOrDefaultAsync(s => s.AssessmentID == assessmentId && s.StudentID == studentId);

        public async Task AddSubmissionAsync(AssessmentSubmission submission) =>
            await _context.AssessmentSubmissions.AddAsync(submission);

        public async Task<Dictionary<int, StudentAssessmentStats>> GetStudentStatsAsync(
            int professorId, IEnumerable<Students> students)
        {
            var studentList = students.ToList();

            var assessments = await _context.Assessments.AsNoTracking()
                .Where(a => a.ProfessorID == professorId)
                .Select(a => new { a.AssessmentID, a.Course, a.Type, a.MaxScore })
                .ToListAsync();

            var assessmentIds = assessments.Select(a => a.AssessmentID).ToList();
            var studentIds = studentList.Select(s => s.StudentID).ToList();

            // no code column here, so this stays light
            var submissions = await _context.AssessmentSubmissions.AsNoTracking()
                .Where(s => studentIds.Contains(s.StudentID) && assessmentIds.Contains(s.AssessmentID))
                .Select(s => new { s.AssessmentID, s.StudentID, s.Score })
                .ToListAsync();

            var result = new Dictionary<int, StudentAssessmentStats>();
            foreach (var st in studentList)
            {
                var mine = assessments
                    .Where(a => string.Equals(a.Course, st.Course, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var maxById = mine.ToDictionary(a => a.AssessmentID, a => a.MaxScore);
                var testIds = mine.Where(a => a.Type == AssessmentType.Test).Select(a => a.AssessmentID).ToHashSet();

                var mySubs = submissions
                    .Where(s => s.StudentID == st.StudentID && maxById.ContainsKey(s.AssessmentID))
                    .ToList();
                var graded = mySubs.Where(s => s.Score != null).ToList();

                double? avg = graded.Count > 0
                    ? graded.Average(s => 100.0 * s.Score!.Value / maxById[s.AssessmentID])
                    : null;

                result[st.StudentID] = new StudentAssessmentStats(
                    mine.Count, mySubs.Count, graded.Count, avg,
                    mySubs.Count(s => testIds.Contains(s.AssessmentID)));
            }
            return result;
        }

        public async Task AddAsync(Assessment assessment) =>
            await _context.Assessments.AddAsync(assessment);

        public void Remove(Assessment assessment) =>
            _context.Assessments.Remove(assessment);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}