using Dapper;
using System.Data;
using TaskFlow.Data;
using TaskFlow.Interfaces;
using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;

namespace TaskFlow.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<User>("dbo.usp_GetUsers", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> CreateAsync(CreateUserDto user)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("Name", user.Name);
                parameters.Add("Email", user.Email);
                parameters.Add("NewUserId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync("dbo.usp_CreateUser", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("NewUserId");
            }
        }

        public async Task<bool> ExistsAsync(int userId) // <-- AÑADIDO
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { UserId = userId };
                return await connection.QuerySingleAsync<bool>(
                    "dbo.usp_UserExists", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { Email = email };
                return await connection.QuerySingleAsync<bool>(
                    "dbo.usp_UserExistsByEmail", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<User> GetByIdAsync(int userId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { UserId = userId };
                return await connection.QuerySingleOrDefaultAsync<User>(
                    "dbo.usp_GetUserById", parameters, commandType: CommandType.StoredProcedure);
            }
        }

    }
}
