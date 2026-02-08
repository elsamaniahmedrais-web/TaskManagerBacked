using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Interfaces.UnitOfWorks;
using TaskManager.Model;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemController : ControllerBase
    {
        private readonly ITaskUnitOfWork _taskUnitOfWork;
        ResponseDto _response;
        public TaskItemController(ITaskUnitOfWork taskUnitOfWork)
        {
            this._taskUnitOfWork = taskUnitOfWork;
            this._response = new ResponseDto();
        }
        [HttpGet("{id:int}")]
        public ResponseDto GetTaskItemById(int id)
        {
            try
            {
                var GetTask = _taskUnitOfWork.TaskItems.GetTaskByIdAsync(u => u.Id == id);
                if (GetTask == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Task not found.";
                    return _response;
                }
                _response.Result = GetTask;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"An error occurred: {ex.Message}";
            }
            return _response;
        }
        [HttpGet("GetAllTasks")]
        public async Task<ResponseDto> GetAllTasks()
        {
            try
            {
                var tasks =  _taskUnitOfWork.TaskItems.GetALlTasksAsync();
                _response.Result = tasks;
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"An error occurred: {ex.Message}";
            }
            return _response;
        }
        [HttpPost("CreateTask")]
        public ResponseDto CreateTask(TaskItem taskItem)
        {
            try
            {
                _taskUnitOfWork.TaskItems.CreateTaskAsync(taskItem);
                _taskUnitOfWork.Save();
                _response.Result = taskItem;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"An error occurred: {ex.Message}";
            }
            return _response;
        }
        [HttpPut("{id:int}")]
        public async Task<ResponseDto> UpdateTask(int id, [FromBody] TaskItem taskItem)
        {
            try
            {
                _taskUnitOfWork.TaskItems.Update(taskItem);
                _taskUnitOfWork.Save();
                _response.Result = taskItem;
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"حدث خطأ: {ex.Message}";
            }
            return _response;
        }

        [HttpDelete("DeleteTask/{id:int}")]
        public ResponseDto DeleteTask(int id)
        {
            try
            {
                var GetTask = _taskUnitOfWork.TaskItems.GetTaskByIdAsync(u => u.Id == id);
                if (GetTask == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Task not found.";
                    return _response;
                }
                _taskUnitOfWork.TaskItems.DeleteTaskAsync(GetTask);
                _taskUnitOfWork.Save();
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"An error occurred: {ex.Message}";
            }
            return _response;
        }
    }
}
