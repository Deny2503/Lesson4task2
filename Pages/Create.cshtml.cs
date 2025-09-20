using Lesson4task2.Data;
using Lesson4task2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lesson4task2.Pages
{
    public class CreateModel : PageModel
    {
        private readonly StudentsContext _context;
        public CreateModel(StudentsContext context) => _context = context;

        [BindProperty]
        public Student Student { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Students.Add(Student);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
