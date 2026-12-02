using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using StudentManagementSystem.Tests.Config;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Base;

[NonParallelizable]
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected WebDriverWait Wait = null!;
    private System.Diagnostics.Stopwatch _testTimer = null!;

    [SetUp]
    public void SetUp()
    {
        _testTimer = System.Diagnostics.Stopwatch.StartNew();
        var options = new ChromeOptions();
        options.AcceptInsecureCertificates = true;
        options.AddArgument("--ignore-certificate-errors");
        if (TestConfig.Headless) options.AddArgument("--headless=new");
        Driver = new ChromeDriver(options);
        Driver.Manage().Window.Maximize();
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    }

    [TearDown]
    public void TearDown()
    {
        string? screenshot = null;
        try { if (Driver is not null) screenshot = ScreenshotHelper.Capture(Driver, TestContext.CurrentContext.Test.ClassName?.Split('.').Last() ?? "Tests", TestContext.CurrentContext.Test.Name); }
        catch { /* Keep teardown/reporting from masking the test outcome. */ }
        var result = TestContext.CurrentContext.Result;
        _testTimer?.Stop();
        var description = TestContext.CurrentContext.Test.Properties.Get("Description")?.ToString() ?? "Historia sin descripción";
        var category = TestContext.CurrentContext.Test.Properties["Category"].FirstOrDefault()?.ToString() ?? "Sin categoría";
        ReportManager.Record(TestContext.CurrentContext.Test.Name, category, description, result.Outcome.Status.ToString(), screenshot, _testTimer?.Elapsed.ToString(@"hh\:mm\:ss\.fff") ?? "00:00:00.000");
        try { Driver?.Quit(); } finally { Driver?.Dispose(); }
    }

    protected void Go(string path) { Driver.Navigate().GoToUrl(TestConfig.BaseUrl.TrimEnd('/') + path); BrowserPacer.Pause(Driver); }
    protected void Login()
    {
        Go("/Login");
        Driver.FindElement(By.Id("username")).SendKeys(TestConfig.Username);
        BrowserPacer.Pause(Driver);
        Driver.FindElement(By.Id("password")).SendKeys(TestConfig.Password);
        BrowserPacer.Pause(Driver);
        Driver.FindElement(By.Id("login-button")).Click();
        BrowserPacer.Pause(Driver);
        Wait.Until(d => !new Uri(d.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase));
    }
    protected static string Unique() => DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString("N")[..6];
}
