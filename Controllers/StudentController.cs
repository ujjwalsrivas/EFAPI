using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyEFApi.Models;
using MyEFApi.Repository;
using System.Threading.Tasks;

namespace MyEFApi.Controllers
{
    [ApiController]
    [Route("students")]
    public class StudentController : Controller
    {
        IStudentRepository studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        [Route("")]
        [HttpGet]
        public async Task<ActionResult> GetAllStudents()
        {

            await Task.Delay(10000);
            var students = await this.studentRepository.GetStudents();
            return Ok(students);
        }

        [Route("")]
        [HttpPost]
        public ActionResult AddStudent([FromBody] Students student)
        {
            return Ok(this.studentRepository.AddStudent(student));
        }

        [Route("")]
        [HttpDelete]
        public ActionResult DeleteStudent(int id)
        {
            return Ok(this.studentRepository.DeleteStudent(id));
        }
    }
}
