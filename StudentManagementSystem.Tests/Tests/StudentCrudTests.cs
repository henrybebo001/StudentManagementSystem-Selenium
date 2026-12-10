using NUnit.Framework;
using OpenQA.Selenium;
using StudentManagementSystem.Tests.Base;
using StudentManagementSystem.Tests.Config;
using StudentManagementSystem.Tests.Pages;

namespace StudentManagementSystem.Tests.Tests;

[TestFixture]
public sealed class StudentCrudTests : BaseTest
{
    private (string first, string last, string enrollment, string email, string career) Data(string? first = null)
    {
        var token = Unique();
        return (first ?? "Al" + token[..8], "St" + token[..8], "E" + Guid.NewGuid().ToString("N")[..19], token + "@example.test", "QA " + token);
    }

    private string Create((string first, string last, string enrollment, string email, string career) student)
    {
        var form = new StudentCreatePage(Driver, Wait);
        form.Open(TestConfig.BaseUrl);
        form.Fill(student.first, student.last, student.enrollment, student.email, student.career);
        form.Submit();

        Wait.Until(d => d.FindElements(By.CssSelector("tbody tr[data-student-row]"))
            .Any(row => row.Text.Contains(student.email, StringComparison.Ordinal)));
        var id = new StudentsIndexPage(Driver, Wait).GetStudentIdByMatricula(student.enrollment);
        return id ?? throw new AssertionException("The newly registered student has no row identifier.");
    }

    private void Cleanup(string? id)
    {
        if (id is null)
            return;

        if (new Uri(Driver.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase))
            Login();

        var page = new StudentsIndexPage(Driver, Wait);
        page.Open(TestConfig.BaseUrl);
        if (Driver.FindElements(By.Id("delete-student-" + id)).Any())
            new StudentDeletePage(Driver, Wait).Delete(id);
    }

    [Test, Category("SS-3"), Description("TC-SS-03 | Registrar un estudiante válido")]
    public void TC_SS_03_RegistrarEstudianteValido_ApareceEnListado()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var row = new StudentsIndexPage(Driver, Wait).GetStudentRowByMatricula(student.enrollment);
            Assert.That(row, Is.Not.Null);
            Assert.That(row!.Value.email, Is.EqualTo(student.email));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-10"), Description("TC-SS-10-01 | Campo obligatorio vacío conserva los datos")]
    public void TC_SS_10_01_CampoObligatorioVacio_MuestraErrorYConservaDatos()
    {
        Login(); var student = Data();
        var form = new StudentCreatePage(Driver, Wait);
        form.Open(TestConfig.BaseUrl);
        form.Fill("", student.last, student.enrollment, student.email, student.career);
        form.Submit();

        Assert.That(form.ValidationVisible, Is.True);
        Assert.That(form.FieldHasError("FirstName"), Is.True);
        Assert.That(form.Value("LastName"), Is.EqualTo(student.last));
        Assert.That(form.Value("EnrollmentNumber"), Is.EqualTo(student.enrollment));
        Assert.That(Driver.Url, Does.Contain("/Create"));
    }

    [Test, Category("SS-3"), Description("TC-SS-03-BOUNDARY | Registrar valores límite permitidos")]
    public void TC_SS_03_BOUNDARY_RegistrarValoresLimite_SeGuarda()
    {
        Login(); var token = Unique();
        var student = ("Al", "St", "E" + Guid.NewGuid().ToString("N")[..19], token + "@example.test", new string('C', 100));
        string? id = null;
        try
        {
            id = Create(student);
            Assert.That(new StudentsIndexPage(Driver, Wait).GetStudentRowByMatricula(student.Item3), Is.Not.Null);
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("TC-SS-04 | Editar un estudiante existente")]
    public void TC_SS_04_EditarEstudiante_ReflejaElCambio()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var updatedFirstName = "Ed" + Unique()[..8];
            new StudentEditPage(Driver, Wait).Update(id, updatedFirstName, student.last, student.enrollment, student.email, student.career);
            Wait.Until(d => d.PageSource.Contains(updatedFirstName, StringComparison.Ordinal));
            Assert.That(Driver.PageSource, Does.Contain(student.email));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("TC-SS-04-EMAIL | La edición rechaza correo inválido")]
    public void TC_SS_04_EMAIL_EditarCorreoInvalido_BloqueaGuardado()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            new StudentEditPage(Driver, Wait).Update(id, student.first, student.last, student.enrollment, "bad-email", student.career);
            Assert.That(Driver.FindElements(By.CssSelector("#edit-email:invalid")).Count, Is.GreaterThan(0));
            Assert.That(Driver.Url, Does.Contain("/"));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-4"), Description("TC-SS-04-BOUNDARY | Editar carrera con longitud máxima")]
    public void TC_SS_04_BOUNDARY_EditarCarreraDeCienCaracteres_Guarda()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var career = new string('L', 100);
            new StudentEditPage(Driver, Wait).Update(id, student.first, student.last, student.enrollment, student.email, career);
            Wait.Until(d => d.PageSource.Contains(career, StringComparison.Ordinal));
            Assert.That(Driver.PageSource, Does.Contain(career));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-5"), Description("TC-SS-05 | Eliminar un estudiante")]
    public void TC_SS_05_EliminarEstudiante_DesapareceDelListado()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            new StudentDeletePage(Driver, Wait).Delete(id);
            id = null;
            Assert.That(Driver.PageSource, Does.Not.Contain(student.email));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-5"), Description("TC-SS-05-404 | Eliminar un ID inexistente conserva el dashboard")]
    public void TC_SS_05_404_EliminarIdInexistente_NoRompeElDashboard()
    {
        Login();
        new StudentDeletePage(Driver, Wait).PostMissingId(TestConfig.BaseUrl);
        new StudentsIndexPage(Driver, Wait).Open(TestConfig.BaseUrl);
        Assert.That(Driver.FindElement(By.CssSelector("h1")).Text, Is.EqualTo("Dashboard"));
    }

    [Test, Category("SS-5"), Description("TC-SS-05-CLEANUP | Eliminar el registro creado por el caso")]
    public void TC_SS_05_CLEANUP_EliminarRegistroPropio_Desaparece()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            new StudentDeletePage(Driver, Wait).Delete(id);
            id = null;
            Wait.Until(d => !d.PageSource.Contains(student.email, StringComparison.Ordinal));
            Assert.That(Driver.PageSource, Does.Not.Contain(student.email));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-8"), Description("TC-SS-08 | Listar estudiante con datos y acciones")]
    public void TC_SS_08_ListarEstudiantes_MuestraDatosYAcciones()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var page = new StudentsIndexPage(Driver, Wait);
            page.Open(TestConfig.BaseUrl);
            var row = page.GetStudentRowByMatricula(student.enrollment);

            Assert.That(row, Is.Not.Null);
            Assert.That(row!.Value.name, Is.EqualTo($"{student.first} {student.last}"));
            Assert.That(row.Value.matricula, Is.EqualTo(student.enrollment));
            Assert.That(row.Value.email, Is.EqualTo(student.email));
            Assert.That(row.Value.career, Is.EqualTo(student.career));
            Assert.That(page.EditButton(id).Displayed, Is.True);
            Assert.That(page.DeleteButton(id).Displayed, Is.True);
            Assert.That(page.DetailsLink(id).Displayed, Is.True);
            Assert.That(page.GetAllDisplayedStudents().Any(s => s.email == student.email), Is.True);
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-9"), Description("TC-SS-09-02 | Buscar sin resultados y restaurar lista")]
    public void TC_SS_09_02_BuscarSinCoincidencias_MuestraMensajeYAlLimpiarRestauraLista()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var page = new StudentsIndexPage(Driver, Wait);
            var initialCount = page.GetAllDisplayedStudents().Count;
            page.Search("SIN-COINCIDENCIAS-" + Unique());
            Wait.Until(_ => page.NoSearchResultsVisible);
            Assert.That(page.GetAllDisplayedStudents(), Is.Empty);

            page.Search("");
            Wait.Until(_ => page.GetAllDisplayedStudents().Count == initialCount);
            Assert.That(page.GetAllDisplayedStudents().Any(s => s.email == student.email), Is.True);
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-9"), Description("TC-SS-09 | Buscar por texto parcial, sin distinguir mayúsculas, y por matrícula")]
    public void TC_SS_09_BuscarParcialIgnoraMayusculas_YFiltraPorMatricula()
    {
        Login(); var first = Data("María"); var second = Data("Marcos"); string? firstId = null; string? secondId = null;
        try
        {
            firstId = Create(first);
            secondId = Create(second);
            var page = new StudentsIndexPage(Driver, Wait);
            page.Search("mAr");
            Wait.Until(_ => page.GetAllDisplayedStudents().Count == 2);
            Assert.That(page.GetAllDisplayedStudents().Select(s => s.email), Does.Contain(first.email).And.Contain(second.email));

            page.Search(second.enrollment);
            Wait.Until(_ => page.GetAllDisplayedStudents().Count == 1);
            Assert.That(page.GetAllDisplayedStudents().Single().matricula, Is.EqualTo(second.enrollment));

            page.Search("");
            Wait.Until(_ => page.GetAllDisplayedStudents().Count >= 2);
            Assert.That(page.GetAllDisplayedStudents().Any(s => s.email == first.email), Is.True);
            Assert.That(page.GetAllDisplayedStudents().Any(s => s.email == second.email), Is.True);
        }
        finally { Cleanup(firstId); Cleanup(secondId); }
    }

    [Test, Category("SS-10"), Description("TC-SS-10-02 | Correo inválido al registrar conserva el formulario")]
    public void TC_SS_10_02_RegistrarCorreoInvalido_MuestraErrorYConservaDatos()
    {
        Login(); var student = Data();
        var form = new StudentCreatePage(Driver, Wait);
        form.Open(TestConfig.BaseUrl);
        form.Fill(student.first, student.last, student.enrollment, "invalid-email", student.career);
        form.Submit();

        Assert.That(form.FieldHasError("Email"), Is.True);
        Assert.That(form.ContainsValidation("Invalid email address"), Is.True);
        Assert.That(form.Value("Email"), Is.EqualTo("invalid-email"));
        Assert.That(form.Value("EnrollmentNumber"), Is.EqualTo(student.enrollment));
    }

    [Test, Category("SS-10"), Description("TC-SS-10-03 | Matrícula duplicada es rechazada")]
    public void TC_SS_10_03_RegistrarMatriculaDuplicada_MuestraError()
    {
        Login(); var existing = Data(); string? id = null;
        try
        {
            id = Create(existing);
            var duplicate = Data();
            duplicate.enrollment = existing.enrollment;
            var form = new StudentCreatePage(Driver, Wait);
            form.Open(TestConfig.BaseUrl);
            form.Fill(duplicate.first, duplicate.last, duplicate.enrollment, duplicate.email, duplicate.career);
            form.Submit();

            Assert.That(form.FieldHasError("EnrollmentNumber"), Is.True);
            Assert.That(form.ContainsValidation("Enrollment number already exists"), Is.True);
            Assert.That(form.Value("Email"), Is.EqualTo(duplicate.email));
            Assert.That(Driver.FindElements(By.CssSelector("tbody tr[data-student-row]"))
                .Any(row => row.Text.Contains(duplicate.email, StringComparison.Ordinal)), Is.False);
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-11"), Description("TC-SS-11 | Cerrar sesión, bloquear URL directa y navegación Atrás")]
    public void TC_SS_11_CerrarSesion_BloqueaAccesoDirectoYAtras()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var index = new StudentsIndexPage(Driver, Wait);
            Driver.Navigate().GoToUrl(TestConfig.BaseUrl.TrimEnd('/') + "/Create");
            Wait.Until(d => d.FindElement(By.Id("logout-button")).Displayed);
            Driver.Navigate().GoToUrl(TestConfig.BaseUrl.TrimEnd('/') + "/Students/Details/" + id);
            Wait.Until(d => d.FindElement(By.Id("logout-button")).Displayed);
            index.Open(TestConfig.BaseUrl);
            index.Logout();
            Assert.That(new Uri(Driver.Url).AbsolutePath, Is.EqualTo("/Login"));

            Go("/");
            Wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Not.Contain(student.email));

            Driver.Navigate().Back();
            Wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/Login", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Not.Contain(student.email));
            Assert.That(Driver.PageSource, Does.Not.Contain("Dashboard"));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-12"), Description("TC-SS-12 | Consultar detalle y volver al listado")]
    public void TC_SS_12_VerDetalle_MuestraTodosLosDatosYPermiteVolver()
    {
        Login(); var student = Data(); string? id = null;
        try
        {
            id = Create(student);
            var index = new StudentsIndexPage(Driver, Wait);
            index.DetailsLink(id).Click();
            Wait.Until(d => d.FindElement(By.Id("student-email")).Displayed);

            Assert.That(Driver.FindElement(By.Id("student-first-name")).Text, Is.EqualTo(student.first));
            Assert.That(Driver.FindElement(By.Id("student-last-name")).Text, Is.EqualTo(student.last));
            Assert.That(Driver.FindElement(By.Id("student-enrollment")).Text, Is.EqualTo(student.enrollment));
            Assert.That(Driver.FindElement(By.Id("student-email")).Text, Is.EqualTo(student.email));
            Assert.That(Driver.FindElement(By.Id("student-career")).Text, Is.EqualTo(student.career));
            Driver.FindElement(By.Id("back-to-list")).Click();
            Wait.Until(d => d.FindElements(By.CssSelector("h1"))
                .Any(h => h.Displayed && h.Text == "Dashboard"));
        }
        finally { Cleanup(id); }
    }

    [Test, Category("SS-12"), Description("TC-SS-12-404 | ID inexistente muestra error controlado")]
    public void TC_SS_12_404_DetalleIdInexistente_MuestraErrorSinRomperLaApp()
    {
        Login();
        Go("/Students/Details/9223372036854775807");
        Wait.Until(d => d.FindElement(By.Id("student-not-found")).Displayed);
        Assert.That(Driver.FindElement(By.Id("student-not-found")).Text, Is.EqualTo("Student not found."));
        Assert.That(Driver.FindElement(By.Id("back-to-list")).Displayed, Is.True);
    }
}
