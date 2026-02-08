
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManager.Data;
using TaskManager.Model;

namespace TaskManager.Interfaces
{
    public class TaskItemRepository<T> : ITaskItemRepository<T> where T : class
    {
        private readonly DataContext _db;
        DbSet<T> dbset;
        public TaskItemRepository(DataContext db)
        {
            _db = db;
            dbset = db.Set<T>();
        }
        public void CreateTaskAsync(T task)
        {
            dbset.Add(task);
        }
        public void DeleteTaskAsync(T task)
        {
            dbset.Remove(task);
        }

        public IEnumerable<T> GetALlTasksAsync(Expression<Func<T, bool>>? filter = null, string? includeProp = null)
        {
            IQueryable<T> query = dbset;
            if(filter != null)
            {
                query = query.Where(filter!);
            }
            if (!string.IsNullOrEmpty(includeProp))
            {
                foreach (var include in includeProp.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(include);
                }
                
            }
            return query.ToList();
        }

        public T GetTaskByIdAsync(Expression<Func<T, bool>> filter, string? includeProp = null)
        {
            IQueryable<T> query = dbset;
            if(filter != null)
            {
                query = query.Where(filter!);
            }
            if(!string.IsNullOrEmpty(includeProp))
            {
                foreach(var include in includeProp.Split(new char[] {','},StringSplitOptions.RemoveEmptyEntries)) 
                {
                    query = query.Include(include);
                }
            }
            return query.FirstOrDefault()!;
        }
    }
}
