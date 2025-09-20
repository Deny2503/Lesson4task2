using Lesson4task2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lesson4task2.Data
{
    public class StudentsContext : DbContext
    {
        public StudentsContext(DbContextOptions<StudentsContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
