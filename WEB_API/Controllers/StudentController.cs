using Entities;
using Microsoft.AspNetCore.Mvc;
using BL_API;


namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent_BL _studentBl;

        public StudentController(IStudent_BL studentBl)
        {
            _studentBl = studentBl;
        }

        // 1. GET: api/Student (שליפת כל התלמידות)
        [HttpGet]
        public ActionResult<List<Student>> Get()
        {
            return Ok(_studentBl.GetAllStudents());
        }

        // 2. GET: api/Student/5 (שליפת תלמידה לפי ID)
        [HttpGet("{id}")]
        public ActionResult<Student> GetById(int id)
        {
            var student = _studentBl.GetStudentById(id);
            if (student == null)
                return NotFound("לא נמצאה תלמידה עם המזהה הזה.");

            return Ok(student);
        }

        // 3. POST: api/Student (הוספת תלמידה חדשה)
        [HttpPost]
        public ActionResult CreateNew([FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
                return BadRequest("חובה להזין שם מלא.");

            _studentBl.AddStudent(student);
            return Ok(student);
        }

        // 4. PUT: api/Student/5 (עדכון תלמידה קיימת)
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Student student)
        {
            student.Id = id;
            bool isUpdated = _studentBl.UpdateStudent(student);
            if (!isUpdated)
                return NotFound("לא נמצאה תלמידה לעדכון.");

            return Ok("התלמידה עודכנה בהצלחה.");
        }

        // 5. DELETE: api/Student/5 (מחיקת תלמידה)
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool isDeleted = _studentBl.DeleteStudent(id);
            if (!isDeleted)
                return NotFound("לא נמצאה תלמידה למחיקה.");

            return Ok("התלמידה נמחקה בהצלחה.");
        }
    }
}