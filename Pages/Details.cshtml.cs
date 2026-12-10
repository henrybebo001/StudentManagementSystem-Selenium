using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Pages;

[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class DetailsModel : PageModel
{
    private readonly IStudentService _studentService;

    public DetailsModel(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public Student? Student { get; private set; }

    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync(long id)
    {
        Student = await _studentService.GetStudentById(id);
        if (Student is null)
        {
            ErrorMessage = "Student not found.";
        }
    }
}
