using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class LoginPage(IWebDriver driver, WebDriverWait wait)
{
    public void Open(string url) { driver.Navigate().GoToUrl(url.TrimEnd('/') + "/Login"); BrowserPacer.Pause(driver); }
    public void Submit(string username, string password)
    {
        driver.FindElement(By.Id("username")).Clear(); driver.FindElement(By.Id("username")).SendKeys(username); BrowserPacer.Pause(driver);
        driver.FindElement(By.Id("password")).Clear(); driver.FindElement(By.Id("password")).SendKeys(password); BrowserPacer.Pause(driver);
        driver.FindElement(By.Id("login-button")).Click(); BrowserPacer.Pause(driver);
    }
    public bool ErrorVisible => driver.FindElements(By.Id("login-error")).Any(e => e.Displayed);
    public bool RequiredMessageVisible => wait.Until(d => d.PageSource.Contains("Username is required.", StringComparison.Ordinal) && d.PageSource.Contains("Password is required.", StringComparison.Ordinal));
}
