using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentDeletePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public StudentDeletePage(IWebDriver driver, WebDriverWait? wait = null)
    {
        _driver = driver;
        _wait = wait ?? new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void Delete(string id)
    {
        _wait.Until(d => d.FindElement(By.Id("delete-student-" + id)).Displayed);
        _driver.FindElement(By.Id("delete-student-" + id)).Click();
        AcceptConfirmation();
        _wait.Until(d => d.FindElements(By.Id("delete-student-" + id)).Count == 0);
    }

    public void PostMissingId(string baseUrl)
    {
        _driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/");
        _wait.Until(d => d.FindElement(By.CssSelector("form[action='/?handler=Delete']")));
        var form = _driver.FindElement(By.CssSelector("form[action='/?handler=Delete']"));
        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].querySelector('input[name=id]').value='9223372036854775807';",
            form
        );
        form.FindElement(By.CssSelector("button[type=submit]")).Click();
        AcceptConfirmation();
        _wait.Until(d => d.FindElements(By.CssSelector("h1"))
            .Any(h => h.Displayed && h.Text == "Dashboard"));
    }

    private void AcceptConfirmation()
    {
        var alert = _wait.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        });
        alert.Accept();
    }
}
