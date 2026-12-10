using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Pages
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class CreateModel : PageModel
    {
        private readonly IStudentService _studentService;

        public CreateModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingStudent = await _studentService.GetStudentByEnrollmentNumber(
                Student.EnrollmentNumber
            );

            if (existingStudent != null)
            {
                ModelState.AddModelError(
                    "Student.EnrollmentNumber",
                    "Enrollment number already exists."
                );

                return Page();
            }

            try
            {
                await _studentService.CreateStudent(Student);

                TempData["SuccessMessage"] =
                    "Student registered successfully.";

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message
                );

                return Page();
            }
        }
    }
}
