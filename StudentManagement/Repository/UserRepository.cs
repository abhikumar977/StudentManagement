using System.Data;
using Dapper;
using StudentManagement.Common;
using StudentManagement.Entity;

namespace StudentManagement.Repository
{
    public interface IUserRepository
    {
        Task<User?> AuthenticateAsync(string username, string password);
    }
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            using var con = GetConnections();
            var parameters = new DynamicParameters();
            parameters.Add("@Username", username);
            parameters.Add("@Password", password);
            return await con.QueryFirstOrDefaultAsync<User>(StoreProcedure.AuthenticateUser, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
