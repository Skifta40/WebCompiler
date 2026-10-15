using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface IAssessmentsRepository
    {
        Task<List<AssessmentSummary>> GetSummariesAsync(int professorId, AssessmentType type);
        Task<Assessment?> GetForProfessorAsync(int assessmentId, int professorId);
        Task<bool> HasSubmissionsAsync(int assessmentId);
        Task<List<AssessmentSubmission>> GetSubmissionsAsync(int assessmentId);
        Task<AssessmentSubmission?> GetSubmissionForProfessorAsync(int submissionId, int professorId);
        Task<List<StudentAssessmentItem>> GetForStudentAsync(Students student, AssessmentType type);
        Task<Assessment?> GetAssessmentForStudentAsync(int assessmentId, Students student);
        Task<AssessmentSubmission?> GetStudentSubmissionAsync(int assessmentId, int studentId);
        Task AddSubmissionAsync(AssessmentSubmission submission);
        Task<Dictionary<int, StudentAssessmentStats>> GetStudentStatsAsync(int professorId, IEnumerable<Students> students);
        Task AddAsync(Assessment assessment);
        void Remove(Assessment assessment);
        Task SaveChangesAsync();
    }
}