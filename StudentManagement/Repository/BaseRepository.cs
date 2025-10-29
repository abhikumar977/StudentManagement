using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.Data.SqlClient;
using StudentManagement.Entity;
using System.Data;

namespace StudentManagement.Repository
{
    public interface IBaseRepository
    {
    }
    public class BaseRepository<T> : IBaseRepository where T : BaseDataTableEntity
    {
        private readonly IConfiguration _Configuration;
      
        public BaseRepository(IConfiguration configuration)
        {
            _Configuration = configuration;
        }
        protected virtual IDbConnection GetConnections()
        {
            return new SqlConnection(_Configuration.GetConnectionString("StudentManagement"));
        }
      
    }
}
