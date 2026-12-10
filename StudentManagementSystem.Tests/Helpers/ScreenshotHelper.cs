using OpenQA.Selenium;

namespace StudentManagementSystem.Tests.Helpers;

public static class ScreenshotHelper
{
    public static string Capture(IWebDriver driver, string fixture, string testName)
    {
        var directory = Path.Combine(ProjectRoot, "evidence", "screenshots", Safe(fixture));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{Safe(testName)}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);
        return path;
    }

    private static string Safe(string value) => string.Concat(value.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
    private static string ProjectRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
}
