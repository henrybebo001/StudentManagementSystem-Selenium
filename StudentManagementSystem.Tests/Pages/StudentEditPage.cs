using OpenQA.Selenium;
using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests.Pages;

public sealed class StudentEditPage(IWebDriver driver)
{
    public void Update(string id, string first, string last, string enrollment, string email, string career)
    {
        driver.FindElement(By.Id("edit-student-" + id)).Click(); BrowserPacer.Pause(driver);
        foreach (var (field, value) in new[] { ("edit-firstname", first), ("edit-lastname", last), ("edit-enrollment", enrollment), ("edit-email", email), ("edit-career", career) })
        { var element = driver.FindElement(By.Id(field)); element.Clear(); element.SendKeys(value); BrowserPacer.Pause(driver); }
        driver.FindElement(By.Id("save-edit-button")).Click(); BrowserPacer.Pause(driver);
    }
}
