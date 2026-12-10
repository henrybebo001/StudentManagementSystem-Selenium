using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentEditPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public StudentEditPage(IWebDriver driver, WebDriverWait wait)
    {
        _driver = driver;
        _wait = wait;
    }

    public void Update(string id, string first, string last, string enrollment, string email, string career)
    {
        _wait.Until(d => d.FindElement(By.Id("edit-student-" + id)).Displayed);
        _driver.FindElement(By.Id("edit-student-" + id)).Click();
        _wait.Until(d => d.FindElement(By.Id("edit-modal")).GetAttribute("class")?.Contains("active") == true);
        foreach (var (field, value) in new[] { ("edit-firstname", first), ("edit-lastname", last), ("edit-enrollment", enrollment), ("edit-email", email), ("edit-career", career) })
        {
            var element = _wait.Until(d => d.FindElement(By.Id(field)));
            element.Clear();
            element.SendKeys(value);
        }
        _wait.Until(d => d.FindElement(By.Id("save-edit-button")).Displayed);
        _driver.FindElement(By.Id("save-edit-button")).Click();
        _wait.Until(d =>
        {
            try
            {
                var modal = d.FindElements(By.Id("edit-modal")).FirstOrDefault();
                if (modal is null || modal.GetAttribute("class")?.Contains("active") != true)
                    return true;

                return (bool)((IJavaScriptExecutor)d).ExecuteScript(
                    "return !document.getElementById('edit-email').checkValidity();"
                )!;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }
}
