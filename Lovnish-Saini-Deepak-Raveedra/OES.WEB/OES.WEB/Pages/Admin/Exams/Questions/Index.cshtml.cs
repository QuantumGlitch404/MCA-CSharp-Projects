using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OES.MODELS.Examinations;
using OES.SERVICES.Examinations;

namespace OES.WEB.Pages.Admin.Exams.Questions;

[Authorize(Policy = "AdminOnly")]
public sealed class IndexModel(IQuestionService questionService, IExamService examService) : PageModel
{
    public Exam? Exam { get; private set; }
    public IReadOnlyList<Question> Questions { get; private set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public decimal TotalQuestionsMarks => Questions.Sum(q => q.Marks);

    public async Task<IActionResult> OnGetAsync(int examId, CancellationToken cancellationToken)
    {
        Exam = await examService.GetByIdAsync(examId, cancellationToken);
        if (Exam is null)
        {
            return NotFound();
        }

        Questions = await questionService.GetByExamIdAsync(examId, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int examId, int id, CancellationToken cancellationToken)
    {
        await questionService.DeleteAsync(id, cancellationToken);
        StatusMessage = "Question deleted successfully.";
        return RedirectToPage(new { examId });
    }

    public async Task<IActionResult> OnPostPublishAsync(int examId, CancellationToken cancellationToken)
    {
        Exam = await examService.GetByIdAsync(examId, cancellationToken);
        if (Exam is null)
        {
            return NotFound();
        }

        var questions = await questionService.GetByExamIdAsync(examId, cancellationToken);
        if (questions.Count == 0)
        {
            ErrorMessage = "Cannot publish an exam without questions. Please add at least 1 question first.";
            return RedirectToPage(new { examId });
        }

        var success = await examService.PublishAsync(examId, cancellationToken);
        if (success)
        {
            StatusMessage = "🎉 Exam successfully verified and published! Students can now attempt this exam.";
        }
        else
        {
            ErrorMessage = "Failed to publish exam. Please check schedule dates.";
        }

        return RedirectToPage(new { examId });
    }
}
