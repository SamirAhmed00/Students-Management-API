using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StudentDataAccessLayer;


namespace StudentWebAPI.Controllers
{
    [Route("api/Students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        [HttpGet("GetAllStudents", Name = "GetAllStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentDTO>> GetAllStudents()
        {
            List<StudentDTO> StudentsList = StudentAPIBusinessLayer.Student.GetAllStudents();
            if (StudentsList.Count == 0)
                return NotFound("No Students Found");

            return Ok(StudentsList);
        }



        [HttpGet("GetPassedStudents", Name = "GetPassedStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentDTO>> GetPassedStudents()
        {
            List<StudentDTO> PassedStudentsList = StudentAPIBusinessLayer.Student.GetPassedStudents();

            if (PassedStudentsList.Count == 0)
                return NotFound("No Students Found");

            return Ok(PassedStudentsList);
        }

        [HttpGet("GetAverageGrades", Name = "GetAverageGrades")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<double> GetAverageGrades()
        {
            double averageGrade = StudentAPIBusinessLayer.Student.GetAverageGrade();

            return Ok(averageGrade);
        }

        [HttpGet("GetStudentByID/{StudentID}", Name = "GetStudentByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<StudentDTO> GetStudentByID(int StudentID)
        {
            StudentAPIBusinessLayer.Student student = StudentAPIBusinessLayer.Student.Find(StudentID);

            if (StudentID <= 0) 
                return BadRequest("Student ID must be greater than zero."); 

            if (student == null)
                return NotFound($"No student found with ID {StudentID}");

            StudentDTO SDTO = student.SDTO;

            return Ok(SDTO);
            
        }

        [HttpPost("AddNewStudent" , Name = "AddNewStudent")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<StudentDTO> AddNewStudent(StudentDTO newStudent)
        {
            if (newStudent == null)
                return BadRequest("Please Add A Valid Student Informations...");

            if (string.IsNullOrWhiteSpace(newStudent.Name) || newStudent.Age <= 0 || newStudent.Grade <= 0 )
                return BadRequest("Invalid student data: Name and Age And Grade are required.");

            StudentAPIBusinessLayer.Student student = new StudentAPIBusinessLayer.Student(new StudentDTO(newStudent.Id, newStudent.Name, newStudent.Age, newStudent.Grade));
            student.Save();

            newStudent.Id = student.ID;

            return CreatedAtRoute("GetStudentByID", new { StudentID = newStudent.Id }, newStudent);

        }

        [HttpDelete("DeleteStudent/{id}", Name = "DeleteStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {
            

            if(id <= 0 )
                return BadRequest("Id Cann't Be Zero Or Lower");

            if (StudentAPIBusinessLayer.Student.DeleteStudent(id))

                return Ok($"Student with ID {id} has been deleted.");
            else
                return NotFound($"Student with ID {id} not found. no rows deleted!");
        }

        [HttpPut("UpdateStudent/{studentId}" , Name = "UpdateStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<StudentDTO> UpdateStudent(int studentId , StudentDTO Updatedstudent)
        {
            if (studentId <= 0)
                return BadRequest("Id Cann't Be Zero Or Lower");

            StudentAPIBusinessLayer.Student student = StudentAPIBusinessLayer.Student.Find(studentId);

            if (student == null)
                return NotFound($"No student found with ID {studentId}");

            student.Name = Updatedstudent.Name;
            student.Age = Updatedstudent.Age;
            student.Grade = Updatedstudent.Grade;
            student.Save();
            return Ok(student.SDTO);
        }
    }
}
