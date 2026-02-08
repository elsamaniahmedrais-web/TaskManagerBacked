namespace TaskManager.Interfaces.UnitOfWorks
{
    public interface ITaskUnitOfWork
    {
        ITaskServices TaskItems { get; }

        public void Save();
    }
}
