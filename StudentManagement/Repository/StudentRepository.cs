using Dapper;
using StudentManagement.Common;
using StudentManagement.Entity;
using System.Data;

namespace StudentManagement.Repository
{
    public interface IStudentRepository
    {
        Task<IEnumerable<StudentResponse>> GetStudentList();
        Task<StudentResponse> GetStudentByIdAsync(int studentId);
        Task<ResponseMessage> InsertStudentAsync(StudentRequestsEntity request);
        //Task<ResponseMessage> UpdateStudentAsync(StudentRequestEntity request);
        Task<ResponseMessage> DeleteStudentAsync(int studentId);
    }
    public class StudentRepository : BaseRepository<StudentResponse>, IStudentRepository
    {
        public StudentRepository(IConfiguration configuration) : base(configuration){ }
        public async Task<IEnumerable<StudentResponse>> GetStudentList()
        {
            using (var con = GetConnections())
            {
                var resp = await con.QueryAsync<StudentResponse>(StoreProcedure.GetStudentList, commandType: CommandType.StoredProcedure);
                return resp.ToList();
            }
        }
        public async Task<StudentResponse> GetStudentByIdAsync(int studentId)
        {
            using (var con = GetConnections())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@StudentId", studentId);
                var result = await con.QueryFirstOrDefaultAsync<StudentResponse>(StoreProcedure.GetStudentById,parameters,commandType: CommandType.StoredProcedure );
                return result;
            }
        }
        public async Task<ResponseMessage> InsertStudentAsync(StudentRequestsEntity request)
        {
            using (var con = GetConnections())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", request.StudentName);
                parameters.Add("@Age", request.Age);
                parameters.Add("@Address", request.Address);
                parameters.Add("@StateId", request.StateId);
                parameters.Add("@PhoneNumber", request.PhoneNumber);
                string photoFileName = null;
                if (request.Photo != null)
                {
                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadsPath))
                        Directory.CreateDirectory(uploadsPath);

                    photoFileName = $"{Guid.NewGuid()}_{request.Photo.FileName}";
                    var filePath = Path.Combine(uploadsPath, photoFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await request.Photo.CopyToAsync(stream);
                    }
                }
                parameters.Add("@PhotoPath", photoFileName ?? string.Empty);
                var subjectTable = new DataTable();
                subjectTable.Columns.Add("SubjectName", typeof(string));
                if (!string.IsNullOrWhiteSpace(request.Subjects))
                {
                    var subjectNames = request.Subjects.Split(',')
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();

                    foreach (var subject in subjectNames)
                    {
                        subjectTable.Rows.Add(subject);
                    }
                }
                parameters.Add("@SubjectList", subjectTable.AsTableValuedParameter("dbo.SubjectTableType"));
                var result = await con.QueryFirstOrDefaultAsync<ResponseMessage>(
                    StoreProcedure.InsertStudent,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result;
            }
        }



        //public async Task<ResponseMessage> UpdateStudentAsync(StudentRequestEntity request)
        //{
        //    using (var con = GetConnections())
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@StudentId", request.StudentId);
        //        parameters.Add("@Name", request.StudentName);
        //        parameters.Add("@Age", request.Age);
        //        parameters.Add("@Address", request.Address);
        //        parameters.Add("@StateId", request.StateId);
        //        parameters.Add("@PhoneNumber", request.PhoneNumber);
        //        parameters.Add("@PhotoPath", request.Photo);

        //        var subjectTable = new DataTable();
        //        subjectTable.Columns.Add("SubjectId", typeof(int));
        //        if (request.Subjects != null && request.Subjects.Any())
        //        {
        //            foreach (var subjectId in request.Subjects)
        //                subjectTable.Rows.Add(subjectId);
        //        }
        //        parameters.Add("@SubjectList", subjectTable.AsTableValuedParameter("dbo.SubjectTableType"));
        //        var result = await con.QueryFirstOrDefaultAsync<ResponseMessage>(StoreProcedure.UpdateStudent, parameters, commandType: CommandType.StoredProcedure);
        //        return result;
        //    }
        //}

        public async Task<ResponseMessage> DeleteStudentAsync(int studentId)
        {
            using (var con = GetConnections())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@StudentId", studentId);
                var result = await con.QueryFirstOrDefaultAsync<ResponseMessage>( StoreProcedure.DeleteStudent, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }

    }
}
