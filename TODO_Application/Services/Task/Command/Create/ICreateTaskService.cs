using TODO_Application.Interfaces.Contexts;
using TODO_Common.DTO;
using TODO_Domain.Task;

namespace TODO_Application.Services.Task.Command.Create
{
    public interface ICreateTaskService
    {
        Task<BaseResultDTO<CreateTaskResultDTO>> ExcuteAsync(CreateTaskRequestInfo reqInfo);
    }

    public class CreateTaskService : ICreateTaskService
    {
        private IDataBaseContext _context;

        public CreateTaskService(IDataBaseContext context)
        {
            _context = context;
        }

        public async Task<BaseResultDTO<CreateTaskResultDTO>> ExcuteAsync(CreateTaskRequestInfo reqInfo)
        {
            var result = new BaseResultDTO<CreateTaskResultDTO>();

            try
            {
                if (reqInfo == null)
                {
                    result.IsSuccess = false;
                    result.Message = "اطلاعات ارسالی معتبر نیست.";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(reqInfo.Subject) ||
                    string.IsNullOrWhiteSpace(reqInfo.Description))
                {
                    result.IsSuccess = false;
                    result.Message = "عنوان و توضیحات الزامی هستند.";
                    return result;
                }

                var newTask = new ToDoTask
                {
                    //Base
                    CreatedDateTime = DateTime.Now,
                    //Entity
                    Subject = reqInfo.Subject,
                    Description = reqInfo.Description,
                    DateTime = reqInfo.DateTime,
                    Duration = reqInfo.Duration,
                    IsDone = reqInfo.IsDone
                };

                await _context.Tasks.AddAsync(newTask);
                await _context.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "تسک با موفقیت ایجاد شد.";
                result.Data = new CreateTaskResultDTO
                {
                    Id = newTask.Id
                };

                return result;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = $"خطا در ایجاد تسک: {ex.Message}";
                return result;
            }
        }
    }
}
