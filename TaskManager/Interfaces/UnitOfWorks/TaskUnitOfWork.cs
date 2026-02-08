using TaskManager.Data;

namespace TaskManager.Interfaces.UnitOfWorks
{
    public class TaskUnitOfWork : ITaskUnitOfWork
    {
        private readonly DataContext _db;
        public ITaskServices TaskItems { get; private set; }
        public TaskUnitOfWork( DataContext db )
        {
            _db = db;
            TaskItems = new TaskServices(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
