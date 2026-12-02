using System.Diagnostics;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Helpers;

public static class BrowserPacer
{
    public static void Pause(IWebDriver driver)
    {
        if (!int.TryParse(Environment.GetEnvironmentVariable("SLOW_MO_MS"), out var delay) || delay <= 0)
            return;

        var timer = Stopwatch.StartNew();
        new WebDriverWait(driver, TimeSpan.FromSeconds(delay / 1000d + 5))
            .Until(_ => timer.ElapsedMilliseconds >= delay);
    }
}
