using System.Collections.Generic;
using MyEFApi.Models;
using MyEFApi.DbContext;
using System.Linq;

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

        public List<Students> GetStudents()
        {
            return _context.Students.ToList();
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
