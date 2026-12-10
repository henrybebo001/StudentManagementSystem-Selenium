using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentCreatePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public StudentCreatePage(IWebDriver driver, WebDriverWait? wait = null)
    {
        _driver = driver;
        _wait = wait ?? new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Open(string baseUrl)
    {
        _driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/Create");
        _wait.Until(d => d.FindElement(By.Id("FirstName")).Displayed);
    }

    public void Fill(string first, string last, string enrollment, string email, string career)
    {
        Set("FirstName", first);
        Set("LastName", last);
        Set("EnrollmentNumber", enrollment);
        Set("Email", email);
        Set("Career", career);
    }

    public void Submit()
    {
        const string submitSelector = "#student-create-form button[type='submit']";
        _wait.Until(d => d.FindElement(By.CssSelector(submitSelector)).Displayed);
        _driver.FindElement(By.CssSelector(submitSelector)).Click();
        _wait.Until(d =>
            !new Uri(d.Url).AbsolutePath.Equals("/Create", StringComparison.OrdinalIgnoreCase) ||
            d.FindElements(By.CssSelector("input.input-validation-error, .validation li")).Any(e => e.Displayed));
    }

    public bool ValidationVisible => _wait.Until(d =>
        d.FindElements(By.CssSelector("input.input-validation-error, .field-validation-error:not(:empty), .validation li"))
            .Any(e => e.Displayed));

    public bool FieldHasError(string id) => _driver.FindElement(By.Id(id)).GetAttribute("class")?.Contains("input-validation-error", StringComparison.Ordinal) == true;

    public string Value(string id) => _driver.FindElement(By.Id(id)).GetAttribute("value") ?? string.Empty;

    public bool ContainsValidation(string text) => _driver.PageSource.Contains(text, StringComparison.OrdinalIgnoreCase);

    private void Set(string id, string value)
    {
        var element = _wait.Until(d => d.FindElement(By.Id(id)));
        element.Clear();
        element.SendKeys(value);
    }
}
