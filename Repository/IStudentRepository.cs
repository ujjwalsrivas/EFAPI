using System.Collections.Generic;
using MyEFApi.Models;
using System.Threading.Tasks;
namespace MyEFApi.Repository
{
    public interface IStudentRepository
    {
        public Task<List<Students>> GetStudents();

        public Students AddStudent(Students student);

        public Students DeleteStudent(int id);
    }
}
