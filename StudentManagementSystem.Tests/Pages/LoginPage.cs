using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StudentManagementSystem.Tests.Pages;

public sealed class LoginPage(IWebDriver driver, WebDriverWait wait)
{
    public void Open(string url)
    {
        driver.Navigate().GoToUrl(url.TrimEnd('/') + "/Login");
        wait.Until(d => d.FindElement(By.Id("username")).Displayed);
    }
    public void Submit(string username, string password)
    {
        var usernameInput = wait.Until(d => d.FindElement(By.Id("username")));
        usernameInput.Clear();
        usernameInput.SendKeys(username);
        var passwordInput = wait.Until(d => d.FindElement(By.Id("password")));
        passwordInput.Clear();
        passwordInput.SendKeys(password);
        wait.Until(d => d.FindElement(By.Id("login-button")).Displayed);
        driver.FindElement(By.Id("login-button")).Click();
        wait.Until(d =>
            (bool)((IJavaScriptExecutor)d).ExecuteScript(
                "const error=document.getElementById('login-error'); const messages=[...document.querySelectorAll('[data-valmsg-for]')]; return location.pathname.toLowerCase() !== '/login' || (error && error.getClientRects().length > 0) || messages.some(e => e.textContent.trim().length > 0);"
            )!);
    }
    public bool ErrorVisible => wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
        "const e=document.getElementById('login-error'); return !!e && e.getClientRects().length > 0;"
    )!);
    public bool RequiredMessageVisible => wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
        "const u=document.querySelector('[data-valmsg-for=Username]'); const p=document.querySelector('[data-valmsg-for=Password]'); return !!u && !!p && u.textContent.includes('Username is required.') && p.textContent.includes('Password is required.');"
    )!);
    public bool InputsAvailable => wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
        "const u=document.getElementById('username'); const p=document.getElementById('password'); return !!u && !!p && u.getClientRects().length > 0 && p.getClientRects().length > 0;"
    )!);
}
