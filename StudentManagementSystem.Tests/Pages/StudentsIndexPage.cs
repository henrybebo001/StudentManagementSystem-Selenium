using OpenQA.Selenium;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentsIndexPage(IWebDriver driver)
{
    public void Open(string baseUrl) { driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/"); BrowserPacer.Pause(driver); }
    public bool Contains(string text) => driver.PageSource.Contains(text, StringComparison.Ordinal);
    public IWebElement EditButton(string id) => driver.FindElement(By.Id("edit-student-" + id));
    public IWebElement DeleteButton(string id) => driver.FindElement(By.Id("delete-student-" + id));
    public void Edit(string id, string first, string last, string enrollment, string email, string career)
    {
        EditButton(id).Click(); BrowserPacer.Pause(driver);
        foreach (var entry in new[] { ("edit-firstname", first), ("edit-lastname", last), ("edit-enrollment", enrollment), ("edit-email", email), ("edit-career", career) })
        { var input = driver.FindElement(By.Id(entry.Item1)); input.Clear(); input.SendKeys(entry.Item2); BrowserPacer.Pause(driver); }
        driver.FindElement(By.Id("save-edit-button")).Click(); BrowserPacer.Pause(driver);
    }
}
