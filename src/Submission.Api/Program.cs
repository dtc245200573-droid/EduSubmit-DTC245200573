var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var assignments = new[]
{
    new Assignment(1, "Bai tap 1", "Tao API dau tien"),
    new Assignment(2, "Bai tap 2", "Giao tiep HTTP Client")
};

// GET /
app.MapGet("/", () => Results.Ok(new { service = "Submission.Api", status = "running" }));

// GET /api/assignments
app.MapGet("/api/assignments", () => Results.Ok(assignments));

// POST /api/submissions
app.MapPost("/api/submissions", (CreateSubmissionRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.StudentCode) || request.AssignmentId <= 0)
    {
        return Results.BadRequest(new { message = "Thieu du lieu hoac assignmentId khong le" });
    }

    var result = new SubmissionResult(
        Guid.NewGuid(),
        request.AssignmentId,
        request.StudentCode,
        "received",
        DateTimeOffset.UtcNow
    );

    return Results.Created($"/api/submissions/{result.Id}", result);
});

app.Run();

record Assignment(int Id, string Title, string Description);
record CreateSubmissionRequest(int AssignmentId, string StudentCode, string RepositoryUrl);
record SubmissionResult(Guid Id, int AssignmentId, string StudentCode, string Status, DateTimeOffset ReceivedAt);