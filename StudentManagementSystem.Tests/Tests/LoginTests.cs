using NUnit.Framework;
using StudentManagementSystem.Tests.Base;
using StudentManagementSystem.Tests.Config;
using StudentManagementSystem.Tests.Pages;

namespace StudentManagementSystem.Tests.Tests;

[TestFixture]
public sealed class LoginTests : BaseTest
{
    [Test, Category("SS-1"), Description("SS-1: Login exitoso")]
    public void Login_ConCredencialesValidas_AbreDashboard()
    {
        var page = new LoginPage(Driver, Wait); page.Open(TestConfig.BaseUrl); page.Submit(TestConfig.Username, TestConfig.Password);
        Wait.Until(d => !new Uri(d.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase));
        Assert.That(Driver.Url, Does.Not.Contain("/Login"));
        Assert.That(Driver.PageSource, Does.Contain("Dashboard"));
    }

    [Test, Category("SS-1"), Description("SS-1: Login exitoso, límite de credenciales")]
    public void Login_ConCamposVacios_MuestraValidacionRequerida()
    {
        var page = new LoginPage(Driver, Wait); page.Open(TestConfig.BaseUrl); page.Submit("", "");
        Assert.That(page.RequiredMessageVisible, Is.True);
        Assert.That(Driver.Url, Does.Contain("/Login"));
    }

    [Test, Category("SS-2"), Description("SS-2: Login fallido con credenciales inválidas")]
    public void Login_ConPasswordInvalida_MuestraErrorSinAcceso()
    {
        var page = new LoginPage(Driver, Wait); page.Open(TestConfig.BaseUrl); page.Submit(TestConfig.Username, "wrong-" + Unique());
        Assert.That(page.ErrorVisible, Is.True);
        Assert.That(Driver.Url, Does.Contain("/Login"));
    }

    [Test, Category("SS-2"), Description("SS-2: Login fallido con campos vacíos")]
    public void Login_ConCamposVacios_NoConcedeAcceso()
    {
        var page = new LoginPage(Driver, Wait); page.Open(TestConfig.BaseUrl); page.Submit("", "");
        Assert.That(Driver.Url, Does.Contain("/Login"));
        Assert.That(page.RequiredMessageVisible, Is.True);
    }
}
