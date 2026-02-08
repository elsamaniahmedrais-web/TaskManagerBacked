using TaskManager.Model;

namespace TaskManager.Interfaces
{
    public interface ITaskServices : ITaskItemRepository<TaskItem>
    {
        public void Update(TaskItem task);
    }
}
