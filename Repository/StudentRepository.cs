using System.Collections.Generic;
using MyEFApi.Models;
using MyEFApi.DbContext;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MyEFApi.Repository
{
    public class StudentRepository : IStudentRepository
    {
        public AppDbContext _context;
        public StudentRepository(AppDbContext context) {
            _context = context;
        }

        public Students AddStudent(Students student)
        {
            if (!_context.Students.Any(x => x.Id == student.Id))
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return student;
            }
            return student;
        }

        public async Task<List<Students>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return students;
        }

        public Students DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(x => x.Id == id);
            if (_context.Students.Any(y => y.Id == id)) { 
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
            return student;
        }
    }
}
