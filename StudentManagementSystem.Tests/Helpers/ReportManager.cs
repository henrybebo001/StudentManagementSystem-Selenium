using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace StudentManagementSystem.Tests.Helpers;

public static class ReportManager
{
    private static readonly object Gate = new();
    private static ExtentReports? _report;
    public static void Start()
    {
        var reportDirectory = Path.Combine(ProjectRoot, "evidence", "report");
        Directory.CreateDirectory(reportDirectory);
        var spark = new ExtentSparkReporter(Path.Combine(reportDirectory, "TestReport.html"));
        _report = new ExtentReports();
        _report.AttachReporter(spark);
    }
    public static void Record(string name, string category, string description, string outcome, string? screenshot, string duration)
    {
        lock (Gate)
        {
            if (_report is null) return;
            var test = _report.CreateTest(name, $"{category} | {description} | Duración: {duration}");
            test.AssignCategory(category);
            if (outcome == "Passed") test.Pass("Prueba aprobada");
            else if (outcome == "Skipped") test.Skip("Prueba omitida");
            else test.Fail("Resultado: " + outcome);
            if (screenshot is not null && File.Exists(screenshot)) test.AddScreenCaptureFromPath(Path.GetRelativePath(Path.Combine(ProjectRoot, "evidence", "report"), screenshot));
        }
    }
    public static void Flush() => _report?.Flush();
    private static string ProjectRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
}
