
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IStudentService _studentService;

        public IndexModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public List<Student> Students { get; set; } = new();

        public int TotalStudents { get; set; }

        public int TotalCareers { get; set; }

        [BindProperty]
        public Student EditStudent { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadDashboardAsync();
        }

        // Update student
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDashboardAsync();
                return Page();
            }

            var updatedStudent = await _studentService.UpdateStudent(
                EditStudent.Id,
                EditStudent
            );

            if (updatedStudent == null)
            {
                return NotFound();
            }

            return RedirectToPage();
        }

        // Delete student
        public async Task<IActionResult> OnPostDeleteAsync(long id)
        {
            var deleted = await _studentService.DeleteStudent(id);

            if (!deleted)
            {
                await LoadDashboardAsync();
                return Page();
            }

            return RedirectToPage();
        }

        // Load dashboard information
        private async Task LoadDashboardAsync()
        {
            Students = (await _studentService.GetAllStudents())
                .OrderBy(s => s.Id)
                .ToList();

            TotalStudents = Students.Count;

            TotalCareers = Students
                .Select(s => s.Career)
                .Distinct()
                .Count();
        }
    }
}
