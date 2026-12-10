using NUnit.Framework;
using OpenQA.Selenium;
using StudentManagementSystem.Tests.Base;
using StudentManagementSystem.Tests.Config;
using StudentManagementSystem.Tests.Pages;

namespace StudentManagementSystem.Tests.Tests;

[TestFixture]
public sealed class LoginTests : BaseTest
{
    [Test, Category("SS-1"), Description("TC-SS-01 | Login válido, controles visibles y contraseña oculta")]
    public void TC_SS_01_LoginValido_AbreDashboardConControlesVisibles()
    {
        var page = new LoginPage(Driver, Wait);
        page.Open(TestConfig.BaseUrl);
        Assert.That(page.InputsAvailable, Is.True);
        Assert.That(Driver.FindElement(By.Id("password")).GetAttribute("type"), Is.EqualTo("password"));

        page.Submit(TestConfig.Username, TestConfig.Password);
        Wait.Until(d => new Uri(d.Url).AbsolutePath == "/");
        Wait.Until(d => d.FindElements(By.CssSelector("h1"))
            .Any(h => h.Displayed && h.Text == "Dashboard"));
        Assert.That(Driver.PageSource, Does.Contain("Dashboard"));
    }

    [Test, Category("SS-2"), Description("TC-SS-02 | Credenciales incorrectas permiten reintentar")]
    public void TC_SS_02_CredencialesInvalidas_MuestraErrorYConservaCampos()
    {
        var page = new LoginPage(Driver, Wait);
        page.Open(TestConfig.BaseUrl);
        page.Submit(TestConfig.Username, "wrong-" + Unique());
        Assert.That(page.ErrorVisible, Is.True);
        Assert.That(page.InputsAvailable, Is.True);
        Assert.That(Driver.FindElement(By.Id("username")).GetAttribute("value"), Is.EqualTo(TestConfig.Username));
        Assert.That(new Uri(Driver.Url).AbsolutePath, Is.EqualTo("/Login"));
    }

    [Test, Category("SS-2"), Description("TC-SS-02-EMPTY-01 | Campos vacíos muestran errores obligatorios")]
    public void TC_SS_02_EMPTY_01_CamposVacios_MuestraValidacionRequerida()
    {
        var page = new LoginPage(Driver, Wait);
        page.Open(TestConfig.BaseUrl);
        page.Submit("", "");
        Assert.That(page.RequiredMessageVisible, Is.True);
        Assert.That(page.InputsAvailable, Is.True);
        Assert.That(new Uri(Driver.Url).AbsolutePath, Is.EqualTo("/Login"));
    }

    [Test, Category("SS-2"), Description("TC-SS-02-EMPTY-02 | Reintento con campos vacíos permanece en login")]
    public void TC_SS_02_EMPTY_02_CamposVacios_NoConcedeAcceso()
    {
        var page = new LoginPage(Driver, Wait);
        page.Open(TestConfig.BaseUrl);
        page.Submit("", "");
        Assert.That(new Uri(Driver.Url).AbsolutePath, Is.EqualTo("/Login"));
        Assert.That(page.RequiredMessageVisible, Is.True);
        Assert.That(page.InputsAvailable, Is.True);
    }
}
