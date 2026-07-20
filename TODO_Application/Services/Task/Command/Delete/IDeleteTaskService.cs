using TODO_Application.Interfaces.Contexts;
using TODO_Common.DTO;

namespace TODO_Application.Services.Task.Command.Delete
{
    public interface IDeleteTaskService
    {
        Task<BaseResultDTO> EcuteAsync(ulong id);
    }

    public class DeleteTaskService : IDeleteTaskService
    {
        private IDataBaseContext _context;

        public DeleteTaskService(IDataBaseContext context)
        {
            _context = context;
        }

        public async Task<BaseResultDTO> EcuteAsync(ulong id)
        {
            var result = new BaseResultDTO();

            try
            {
                if (id == 0)
                {
                    result.IsSuccess = false;
                    result.Message = "شناسه تسک معتبر نیست.";
                    return result;
                }

                var task = await _context.Tasks.FindAsync(id);

                if (task == null)
                {
                    result.IsSuccess = false;
                    result.Message = "تسک مورد نظر یافت نشد.";
                    return result;
                }
                
                task.IsDeleted = true;

                await _context.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "تسک با موفقیت حذف شد.";
                return result;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = $"خطا در حذف تسک: {ex.Message}";
                return result;
            }
        }
    }
}
