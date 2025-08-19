using System.Collections.Generic;
using MyEFApi.Models;
namespace MyEFApi.Repository
{
    public interface IStudentRepository
    {
        public List<Students> GetStudents();

        public Students AddStudent(Students student);

        public Students DeleteStudent(int id);
    }
}
