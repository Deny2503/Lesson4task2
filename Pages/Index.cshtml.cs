using Lesson4task2.Data;
using Lesson4task2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lesson4task2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StudentsContext _context;
        public IndexModel(StudentsContext context) => _context = context;

        public IList<Student> Students { get; set; } = new List<Student>();

        public async Task OnGetAsync()
        {
            Students = await _context.Students.ToListAsync();
        }
    }
}
