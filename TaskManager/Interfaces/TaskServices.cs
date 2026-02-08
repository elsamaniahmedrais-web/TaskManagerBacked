using TaskManager.Data;
using TaskManager.Model;

namespace TaskManager.Interfaces
{
    public class TaskServices : TaskItemRepository<TaskItem> , ITaskServices
    {
        private readonly DataContext _db;
        public TaskServices(DataContext db) : base(db)
        {
            _db = db;
        }

        public void Update(TaskItem task)
        {
            _db.Update(task);
        }
    }
}
