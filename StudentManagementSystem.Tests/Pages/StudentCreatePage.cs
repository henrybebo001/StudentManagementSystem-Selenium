using OpenQA.Selenium;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentCreatePage(IWebDriver driver)
{
    public void Open(string baseUrl) { driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/Create"); BrowserPacer.Pause(driver); }
    public void Fill(string first, string last, string enrollment, string email, string career)
    {
        Set("FirstName", first); Set("LastName", last); Set("EnrollmentNumber", enrollment); Set("Email", email); Set("Career", career);
    }
    public void Submit() { driver.FindElement(By.CssSelector("button[type='submit']")).Click(); BrowserPacer.Pause(driver); }
    public bool ValidationVisible => driver.FindElements(By.CssSelector(".validation li, input:invalid")).Any(e => e.Displayed);
    private void Set(string id, string value) { var element = driver.FindElement(By.Id(id)); element.Clear(); element.SendKeys(value); BrowserPacer.Pause(driver); }
}
