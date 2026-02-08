using System.Linq.Expressions;

namespace TaskManager.Interfaces
{
    public interface ITaskItemRepository<T> where T : class
    {
        public IEnumerable<T> GetALlTasksAsync(Expression<Func<T, bool>>? filter = null, string? includeProp = null);
        public T GetTaskByIdAsync(Expression<Func<T, bool>> filter, string? includeProp = null);
        public void CreateTaskAsync(T task);
        public void DeleteTaskAsync(T task);
    }
}
