using Dapper;
using System.Data;
using TaskFlow.Data;
using TaskFlow.Interfaces;

namespace TaskFlow.Repositories
{
    public class StatusRepository : IStatusRepository
    {
        private readonly DapperContext _context;

        public StatusRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<int?> GetStatusIdByNameAsync(string name)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { Name = name };
                return await connection.QuerySingleOrDefaultAsync<int?>(
                    "dbo.usp_GetStatusIdByName", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
