using Microsoft.EntityFrameworkCore;
using TODO_Application.Interfaces.Contexts;
using TODO_Common.DTO;

namespace TODO_Application.Services.Task.Query.GetList
{
    public interface IGetTasksService
    {
        Task<BaseResultDTO<List<GetTaskResultDTO>>> ExcuteAsync(ulong? id = null);
    }

    public class GetTasksService : IGetTasksService
    {
        private readonly IDataBaseContext _context;

        public GetTasksService(IDataBaseContext context)
        {
            _context = context;
        }

        public async Task<BaseResultDTO<List<GetTaskResultDTO>>> ExcuteAsync(ulong? id = null)
        {
            try
            {
                var query = _context.Tasks.AsQueryable();
                query = query.Where(t => t.IsDeleted == false);

                if (id.HasValue)
                {
                    query = query.Where(t => t.Id == id.Value && t.IsDeleted == false);
                }

                var tasks = await query
                    .Select(t => new GetTaskResultDTO
                    {
                        Id = t.Id,
                        Subject = t.Subject,
                        Description = t.Description,
                        IsDone = t.IsDone,
                        DateTime = t.DateTime,
                        Duration = t.Duration
                    })
                    .ToListAsync();

                return new BaseResultDTO<List<GetTaskResultDTO>>
                {
                    IsSuccess = true,
                    Data = tasks,
                    Message = tasks.Count > 0 ? "Tasks retrieved successfully." : "No tasks found."
                };
            }
            catch (Exception ex)
            {
                return new BaseResultDTO<List<GetTaskResultDTO>>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
