using OpenQA.Selenium;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentsIndexPage(IWebDriver driver)
{
    public void Open(string baseUrl) { driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/"); BrowserPacer.Pause(driver); }
    public bool Contains(string text) => driver.PageSource.Contains(text, StringComparison.Ordinal);
    public (string name, string matricula, string email, string career)? GetStudentRowByMatricula(string matricula)
    {
        var row = driver.FindElements(By.CssSelector("tbody tr"))
            .FirstOrDefault(r => r.Displayed &&
                r.FindElements(By.CssSelector("[data-enrollment]"))
                    .Any(e => e.GetAttribute("data-enrollment") == matricula));

        if (row is null)
            return null;

        var cells = row.FindElements(By.CssSelector("td"));
        if (cells.Count < 6)
            return null;

        var enrollment = row.FindElement(By.CssSelector("[data-enrollment]"))
            .GetAttribute("data-enrollment") ?? string.Empty;
        return ($"{cells[1].Text} {cells[2].Text}".Trim(), enrollment, cells[3].Text, cells[4].Text);
    }
    public List<(string name, string matricula, string email, string career)> GetAllDisplayedStudents()
    {
        return driver.FindElements(By.CssSelector("tbody tr"))
            .Where(r => r.Displayed && r.FindElements(By.CssSelector("td")).Count >= 6)
            .Select(r =>
            {
                var cells = r.FindElements(By.CssSelector("td"));
                var enrollment = r.FindElement(By.CssSelector("[data-enrollment]"))
                    .GetAttribute("data-enrollment") ?? string.Empty;
                return ($"{cells[1].Text} {cells[2].Text}".Trim(), enrollment, cells[3].Text, cells[4].Text);
            })
            .ToList();
    }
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
