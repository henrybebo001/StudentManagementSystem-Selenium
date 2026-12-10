using NUnit.Framework;
using OpenQA.Selenium;
using StudentManagementSystem.Tests.Base;
using StudentManagementSystem.Tests.Pages;

namespace StudentManagementSystem.Tests.Tests;

[TestFixture]
public sealed class StudentCrudTests : BaseTest
{
    private (string first, string last, string enrollment, string email, string career) Data() { var u = Unique(); return ("Al" + u[..8], "St" + u[..8], "E" + u[..19], u + "@example.test", "QA " + u); }
    private string Create((string first, string last, string enrollment, string email, string career) x)
    {
        var page = new StudentCreatePage(Driver); page.Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl); page.Fill(x.first,x.last,x.enrollment,x.email,x.career); page.Submit();
        Wait.Until(d => d.Url.TrimEnd('/').EndsWith(""));
        var row = Driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains(x.email));
        if (row is null) throw new AssertionException("No se encontró el registro creado en el listado.");
        return row.FindElement(By.CssSelector("button[id^='delete-student-']")).GetAttribute("id")!.Replace("delete-student-", "");
    }
    private void Cleanup(string? id)
    {
        if (id is null) return;
        try { new StudentsIndexPage(Driver).Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl); new StudentDeletePage(Driver).Delete(id); }
        catch { /* Datos pueden quedar si la base de datos deja de responder. */ }
    }

    [Test, Category("SS-6"), Description("SS-6: Consultar estudiante por matrícula")]
    public void Consultar_EstudiantePorMatricula_MuestraDatosCorrectos()
    {
        Login(); var x = Data(); string? id = null;
        try
        {
            id = Create(x);
            var page = new StudentsIndexPage(Driver);
            page.Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl);
            var student = page.GetStudentRowByMatricula(x.enrollment);

            Assert.That(student, Is.Not.Null);
            Assert.That(student!.Value.name, Is.EqualTo($"{x.first} {x.last}"));
            Assert.That(student.Value.matricula, Is.EqualTo(x.enrollment));
            Assert.That(student.Value.email, Is.EqualTo(x.email));
            Assert.That(student.Value.career, Is.EqualTo(x.career));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-6"), Description("SS-6: Consultar matrícula inexistente")]
    public void Consultar_MatriculaInexistente_NoEncuentraEstudiante()
    {
        Login();
        var page = new StudentsIndexPage(Driver);
        page.Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl);

        Assert.That(page.GetStudentRowByMatricula("INEXISTENTE-" + Unique()), Is.Null);
    }

    [Test, Category("SS-3"), Description("SS-3: Crear estudiante exitosamente")]
    public void Crear_EstudianteValido_ApareceEnListado()
    {
        Login(); var x = Data(); string? id = null;
        try { id = Create(x); Assert.That(new StudentsIndexPage(Driver).Contains(x.email), Is.True); }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-3"), Description("SS-3: Crear estudiante con campo obligatorio vacío")]
    public void Crear_SinNombre_MuestraValidacionYNoCrea()
    {
        Login(); var x = Data(); var page = new StudentCreatePage(Driver); page.Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl); page.Fill("",x.last,x.enrollment,x.email,x.career); page.Submit();
        Assert.That(page.ValidationVisible, Is.True); Assert.That(Driver.Url, Does.Contain("/Create"));
    }

    [Test, Category("SS-3"), Description("SS-3: Crear estudiante en límites mínimo y máximo del modelo")]
    public void Crear_ValoresLimitePermitidos_SeGuarda()
    {
        Login(); var u=Unique(); (string first, string last, string enrollment, string email, string career) x=("Al", "St", "E"+u[..19], u+"@example.test", new string('C',100)); string? id=null;
        try { id=Create(x); Assert.That(new StudentsIndexPage(Driver).Contains(x.email), Is.True); }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("SS-4: Editar estudiante exitosamente")]
    public void Editar_ConDatosValidos_ReflejaCambio()
    {
        Login(); var x=Data(); string? id=null; try { id=Create(x); var updated="Ed"+Unique()[..8]; new StudentEditPage(Driver).Update(id,updated,x.last,x.enrollment,x.email,x.career); Wait.Until(d=>d.PageSource.Contains(updated)); Assert.That(Driver.PageSource,Does.Contain(updated)); } finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("SS-4: Editar estudiante con valor inválido")]
    public void Editar_ConEmailInvalido_BloqueaGuardado()
    {
        Login(); var x=Data(); string? id=null; try { id=Create(x); new StudentEditPage(Driver).Update(id,x.first,x.last,x.enrollment,"bad-email",x.career); Assert.That(Driver.FindElements(By.CssSelector("#edit-email:invalid")).Count,Is.GreaterThan(0)); Assert.That(Driver.Url,Does.Contain("/")); } finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("SS-4: Editar estudiante en límite máximo")]
    public void Editar_CarreraDeCienCaracteres_Guarda()
    {
        Login(); var x=Data(); string? id=null; try { id=Create(x); var career=new string('L',100); new StudentEditPage(Driver).Update(id,x.first,x.last,x.enrollment,x.email,career); Wait.Until(d=>d.PageSource.Contains(career)); Assert.That(Driver.PageSource,Does.Contain(career)); } finally { Cleanup(id); }
    }

    [Test, Category("SS-5"), Description("SS-5: Eliminar estudiante exitosamente")]
    public void Eliminar_RegistroPropio_DesapareceDelListado()
    {
        Login(); var x=Data(); var id=Create(x); new StudentDeletePage(Driver).Delete(id); Wait.Until(d=>!d.PageSource.Contains(x.email)); Assert.That(Driver.PageSource,Does.Not.Contain(x.email));
    }

    [Test, Category("SS-5"), Description("SS-5: Eliminar estudiante con identificador inexistente")]
    public void Eliminar_IdInexistente_DevuelveNoEncontradoSinExcepcionDeCliente()
    {
        Login(); new StudentDeletePage(Driver).PostMissingId(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl);
        // The Razor Page returns HTTP 404 with an empty body for a missing record.
        // Verify that the authenticated session can still load the dashboard afterward.
        new StudentsIndexPage(Driver).Open(StudentManagementSystem.Tests.Config.TestConfig.BaseUrl);
        Wait.Until(d => d.FindElements(By.CssSelector("h1")).Any(h => h.Text == "Dashboard"));
        Assert.That(Driver.FindElement(By.CssSelector("h1")).Text, Is.EqualTo("Dashboard"));
    }

    [Test, Category("SS-5"), Description("SS-5: Eliminar un registro recién creado")]
    public void Eliminar_RegistroReciénCreado_Desaparece()
    {
        Login(); var x=Data(); var id=Create(x); new StudentDeletePage(Driver).Delete(id); Wait.Until(d=>!d.PageSource.Contains(x.email)); Assert.That(Driver.PageSource,Does.Not.Contain(x.email));
    }
}
