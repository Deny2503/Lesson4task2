using Lesson4task2.Data;
using Lesson4task2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lesson4task2.Pages
{
    public class EditModel : PageModel
    {
        private readonly StudentsContext _context;
        public EditModel(StudentsContext context) => _context = context;

        [BindProperty]
        public Student Student { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _context.Students.FindAsync(id);
            if (Student == null) return RedirectToPage("Index");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Students.Update(Student);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
