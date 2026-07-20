using Microsoft.EntityFrameworkCore;
using TODO_Application.Interfaces.Contexts;
using TODO_Common.DTO;

namespace TODO_Application.Services.Task.Command.Update
{
    public interface IUpdateTaskService
    {
        Task<BaseResultDTO> ExcuteAsync(UpdateTaskRequestInfo reqInfo);
    }

    public class UpdateTaskService : IUpdateTaskService
    {
        private readonly IDataBaseContext _context;

        public UpdateTaskService(IDataBaseContext context)
        {
            _context = context;
        }

        public async Task<BaseResultDTO> ExcuteAsync(UpdateTaskRequestInfo reqInfo)
        {
            if (reqInfo == null || reqInfo.Id == 0)
            {
                return new BaseResultDTO
                {
                    IsSuccess = false,
                    Message = "اطلاعات ارسالی معتبر نیست."
                };
            }

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == reqInfo.Id);
            if (task == null)
            {
                return new BaseResultDTO
                {
                    IsSuccess = false,
                    Message = "تسک مورد نظر یافت نشد."
                };
            }

            // فقط فیلدهایی که مقدار دارند را به‌روزرسانی میشود
            if (reqInfo.Subject != null)
                task.Subject = reqInfo.Subject;
            if (reqInfo.Description != null)
                task.Description = reqInfo.Description;
            if (reqInfo.IsDone.HasValue)
                task.IsDone = reqInfo.IsDone.Value;
            if (reqInfo.DateTime.HasValue)
                task.DateTime = reqInfo.DateTime.Value;
            if (reqInfo.Duration.HasValue)
                task.Duration = reqInfo.Duration;

            task.UpdatedDateTime = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
                return new BaseResultDTO
                {
                    IsSuccess = true,
                    Message = "تسک با موفقیت ویرایش شد."
                };
            }
            catch (Exception ex)
            {
                return new BaseResultDTO
                {
                    IsSuccess = false,
                    Message = $"خطا در ذخیره‌سازی: {ex.Message}"
                };
            }
        }
    }
}
