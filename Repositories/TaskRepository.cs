using Dapper;
using System.Data;
using TaskFlow.Data;
using TaskFlow.Interfaces;
using WebApiTaskManager.DTOs;

namespace TaskFlow.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DapperContext _context;

        public TaskRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new { TaskId = taskId };
                return await connection.QuerySingleOrDefaultAsync<TaskDto>(
                    "dbo.usp_GetTaskById", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<TaskDto>> GetTasksFilteredAsync(int? userId, int? statusId, string? priority, string? tag)
        {
            using (var connection = _context.CreateConnection())
            {
                // El nombre del procedimiento almacenado
                var sp = "dbo.usp_GetTasksFiltered";

                // Los parámetros se pasan como un objeto anónimo.
                // Los nombres de las propiedades DEBEN coincidir con los nombres de los parámetros del SP.
                var parameters = new { UserId = userId, StatusId = statusId, Priority = priority, Tag = tag };

                // QueryAsync ejecuta el SP y mapea los resultados a una lista de TaskDto.
                var tasks = await connection.QueryAsync<TaskDto>(sp, parameters, commandType: CommandType.StoredProcedure);
                return tasks;
            }
        }

        public async Task<int> CreateTaskAsync(CreateTaskDto task)
        {
            using (var connection = _context.CreateConnection())
            {
                var sp = "dbo.usp_CreateTask";

                // Para manejar parámetros de SALIDA (OUTPUT), usamos DynamicParameters.
                var parameters = new DynamicParameters();
                parameters.Add("Title", task.Title);
                parameters.Add("UserId", task.UserId);
                parameters.Add("AdditionalInfo", task.AdditionalInfo);
                // Definimos el parámetro de salida
                parameters.Add("NewTaskId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                // ExecuteAsync es para operaciones que no devuelven un conjunto de filas (INSERT, UPDATE, DELETE).
                await connection.ExecuteAsync(sp, parameters, commandType: CommandType.StoredProcedure);

                // Obtenemos el valor del parámetro de salida.
                int newTaskId = parameters.Get<int>("NewTaskId");
                return newTaskId;
            }
        }

        public async Task UpdateTaskStatusAsync(int taskId, int newStatusId)
        {
            using (var connection = _context.CreateConnection())
            {
                var sp = "dbo.usp_UpdateTaskStatus";
                var parameters = new { TaskId = taskId, NewStatusId = newStatusId };

                await connection.ExecuteAsync(sp, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateTaskJsonFieldAsync(int taskId, string jsonPath, string newValue)
        {
            using (var connection = _context.CreateConnection())
            {
                var sp = "dbo.usp_UpdateTaskJsonField";
                var parameters = new { TaskId = taskId, JsonPath = jsonPath, NewValue = newValue };

                await connection.ExecuteAsync(sp, parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }

}
