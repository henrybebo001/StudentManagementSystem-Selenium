using OpenQA.Selenium;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentDeletePage(IWebDriver driver)
{
    public void Delete(string id)
    {
        driver.FindElement(By.Id("delete-student-" + id)).Click();
        BrowserPacer.Pause(driver);
        driver.SwitchTo().Alert().Accept();
        BrowserPacer.Pause(driver);
    }
    public void PostMissingId(string baseUrl)
    {
        driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/");
        BrowserPacer.Pause(driver);
        var form = driver.FindElement(By.CssSelector("form[action='/?handler=Delete']"));
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].querySelector('input[name=id]').value='9223372036854775807';", form);
        BrowserPacer.Pause(driver);
        form.FindElement(By.CssSelector("button[type=submit]")).Click();
        BrowserPacer.Pause(driver);
        driver.SwitchTo().Alert().Accept();
        BrowserPacer.Pause(driver);
    }
}
