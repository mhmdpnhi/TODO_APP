using Microsoft.AspNetCore.Mvc;
using TODO_Application.Services.Task.Command.Create;
using TODO_Application.Services.Task.Command.Update;
using TODO_Application.Services.Task.Command.Delete;
using TODO_Application.Services.Task.Query.GetList;
using TODO_Common.DTO;

namespace EndPoint_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ICreateTaskService _createTaskService;
        private readonly IUpdateTaskService _updateTaskService;
        private readonly IDeleteTaskService _deleteTaskService;
        private readonly IGetTasksService _getTasksService;

        public TaskController(
            ICreateTaskService createTaskService,
            IUpdateTaskService updateTaskService,
            IDeleteTaskService deleteTaskService,
            IGetTasksService getTasksService)
        {
            _createTaskService = createTaskService;
            _updateTaskService = updateTaskService;
            _deleteTaskService = deleteTaskService;
            _getTasksService = getTasksService;
        }

        // POST: api/Task/Create
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateTaskRequestInfo task)
        {
            if (task == null)
                return BadRequest("اطلاعات ارسالی معتبر نیست.");

            var result = await _createTaskService.ExcuteAsync(task);
            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        // PUT: api/Task/Update
        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateTaskRequestInfo task)
        {
            if (task == null)
                return BadRequest("اطلاعات ارسالی معتبر نیست.");

            var result = await _updateTaskService.ExcuteAsync(task);
            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        // DELETE: api/Task/Delete/{id}
        [HttpDelete]
        [Route("Delete/{id:ulong}")]
        public async Task<IActionResult> Delete([FromRoute] ulong id)
        {
            if (id == 0)
                return BadRequest("شناسه تسک معتبر نیست.");

            var result = await _deleteTaskService.EcuteAsync(id);
            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        // GET: api/Task/GetList
        // GET: api/Task/GetList?id=1
        [HttpGet]
        [Route("GetList")]
        public async Task<IActionResult> GetList([FromQuery] ulong? id = null)
        {
            var result = new BaseResultDTO<List<GetTaskResultDTO>>();

            if (id is not null)
                result = await _getTasksService.ExcuteAsync(id);
            else
                result = await _getTasksService.ExcuteAsync();

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
