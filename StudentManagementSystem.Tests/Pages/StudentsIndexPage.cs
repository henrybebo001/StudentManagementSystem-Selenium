using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentsIndexPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public StudentsIndexPage(IWebDriver driver, WebDriverWait? wait = null)
    {
        _driver = driver;
        _wait = wait ?? new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open(string baseUrl)
    {
        _driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/");
        _wait.Until(d => d.FindElements(By.CssSelector("h1"))
            .Any(h => h.Displayed && h.Text == "Dashboard"));
    }

    public bool Contains(string text) => _driver.PageSource.Contains(text, StringComparison.Ordinal);

    public (string name, string matricula, string email, string career)? GetStudentRowByMatricula(string matricula)
    {
        var row = _driver.FindElements(By.CssSelector("tbody tr[data-student-row]"))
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

    public string? GetStudentIdByMatricula(string matricula)
    {
        var row = _driver.FindElements(By.CssSelector("tbody tr[data-student-row]"))
            .FirstOrDefault(r => r.FindElements(By.CssSelector("[data-enrollment]"))
                .Any(e => e.GetAttribute("data-enrollment") == matricula));
        return row?.FindElement(By.CssSelector("[data-id]"))
            .GetAttribute("data-id");
    }

    public List<(string name, string matricula, string email, string career)> GetAllDisplayedStudents()
    {
        return _driver.FindElements(By.CssSelector("tbody tr[data-student-row]"))
            .Where(r => r.Displayed)
            .Select(r =>
            {
                var cells = r.FindElements(By.CssSelector("td"));
                var enrollment = r.FindElement(By.CssSelector("[data-enrollment]"))
                    .GetAttribute("data-enrollment") ?? string.Empty;
                return ($"{cells[1].Text} {cells[2].Text}".Trim(), enrollment, cells[3].Text, cells[4].Text);
            })
            .ToList();
    }

    public bool NoStudentsMessageVisible => _driver.FindElements(By.Id("empty-students-row"))
        .Any(e => e.Displayed && e.Text.Contains("No hay estudiantes registrados", StringComparison.Ordinal));

    public bool NoSearchResultsVisible => _driver.FindElements(By.Id("search-no-results"))
        .Any(e => e.Displayed && e.Text.Contains("No se encontraron estudiantes", StringComparison.Ordinal));

    public void Search(string text)
    {
        var search = _wait.Until(d => d.FindElement(By.Id("student-search")));
        if (string.IsNullOrEmpty(text))
        {
            search.SendKeys(Keys.Control + "a");
            search.SendKeys(Keys.Backspace);
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
                search
            );
        }
        else
        {
            search.Clear();
            search.SendKeys(text);
        }
        _wait.Until(d => d.FindElement(By.Id("student-search")).GetAttribute("value") == text);
    }

    public IWebElement EditButton(string id) => _wait.Until(d => d.FindElement(By.Id("edit-student-" + id)));
    public IWebElement DeleteButton(string id) => _wait.Until(d => d.FindElement(By.Id("delete-student-" + id)));
    public IWebElement DetailsLink(string id) => _wait.Until(d => d.FindElement(By.Id("view-student-" + id)));

    public void Edit(string id, string first, string last, string enrollment, string email, string career)
    {
        EditButton(id).Click();
        _wait.Until(d => d.FindElement(By.Id("edit-modal")).GetAttribute("class")?.Contains("active") == true);
        foreach (var (field, value) in new[] { ("edit-firstname", first), ("edit-lastname", last), ("edit-enrollment", enrollment), ("edit-email", email), ("edit-career", career) })
        {
            var input = _wait.Until(d => d.FindElement(By.Id(field)));
            input.Clear();
            input.SendKeys(value);
        }
        _wait.Until(d => d.FindElement(By.Id("save-edit-button")).Displayed);
        _driver.FindElement(By.Id("save-edit-button")).Click();
        _wait.Until(d => !d.FindElements(By.Id("edit-modal")).Any(e => e.Displayed && e.GetAttribute("class")?.Contains("active") == true));
    }

    public void Logout()
    {
        _wait.Until(d => d.FindElement(By.Id("logout-button")).Displayed);
        _driver.FindElement(By.Id("logout-button")).Click();
        _wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase));
    }
}
