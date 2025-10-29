using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity;
using StudentManagement.Repository;
using System.Net;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet("list")]
        public async Task<APIResponse<IEnumerable<StudentResponse>>> GetAllStudents()
        {
            try
            {
                var students = await _studentRepository.GetStudentList();

                if (students == null || !students.Any())
                {
                    return new APIResponse<IEnumerable<StudentResponse>>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "No student records found",
                        Result = null
                    };
                }

                return new APIResponse<IEnumerable<StudentResponse>>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Students retrieved successfully",
                    Result = students
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<IEnumerable<StudentResponse>>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = ex.Message,
                    Result = null
                };
            }
        }

        [HttpGet("{studentId}")]
        public async Task<APIResponse<StudentResponse>> GetStudentById(int studentId)
        {
            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(studentId);

                if (student == null)
                {
                    return new APIResponse<StudentResponse>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "Student not found",
                        Result = null
                    };
                }

                return new APIResponse<StudentResponse>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Student retrieved successfully",
                    Result = student
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<StudentResponse>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = ex.Message,
                    Result = null
                };
            }
        }

        [HttpPost("insert")]
        public async Task<APIResponse<ResponseMessage>> InsertStudent([FromForm] StudentRequestsEntity request)
        {
            try
            {
                var result = await _studentRepository.InsertStudentAsync(request);

                return new APIResponse<ResponseMessage>
                {
                    Status = "Success",
                    StatusCode = HttpStatusCode.OK,
                    Message = "Student inserted successfully",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<ResponseMessage>
                {
                    Status = "Error",
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = ex.Message,
                    Result = null
                };
            }
        }

        //[HttpPut("update")]
        //public async Task<APIResponse<ResponseMessage>> UpdateStudent([FromBody] StudentRequestEntity request)
        //{
        //    try
        //    {
        //        var result = await _studentRepository.UpdateStudentAsync(request);

        //        return new APIResponse<ResponseMessage>
        //        {
        //            StatusCode = HttpStatusCode.OK,
        //            Message = "Student updated successfully",
        //            Result = result
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return new APIResponse<ResponseMessage>
        //        {
        //            StatusCode = HttpStatusCode.InternalServerError,
        //            Message = ex.Message,
        //            Result = null
        //        };
        //    }
        //}

        [HttpDelete("delete/{studentId}")]
        public async Task<APIResponse<ResponseMessage>> DeleteStudent(int studentId)
        {
            try
            {
                var result = await _studentRepository.DeleteStudentAsync(studentId);

                return new APIResponse<ResponseMessage>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Student deleted successfully",
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<ResponseMessage>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = ex.Message,
                    Result = null
                };
            }
        }
    }
}
