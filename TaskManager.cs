public class TaskManager
{
    private readonly TaskStorageHelper _storage;

    public TaskManager()
    {
        _storage = new TaskStorageHelper();
    }

    public string AddTask(string title,
                          string description,
                          string reminder)
    {
        _storage.AddTask(title,
                         description,
                         reminder);

        ActivityLogger.Log(
            $"Task added: {title}");

        return $"Task '{title}' added successfully.";
    }

    public List<CyberTask> GetAllTasks()
    {
        return _storage.LoadTasks();
    }

    public void MarkAsComplete(int id)
    {
        _storage.MarkAsComplete(id);

        ActivityLogger.Log(
            $"Task marked complete (ID {id})");
    }

    public void DeleteTask(int id)
    {
        _storage.DeleteTask(id);

        ActivityLogger.Log(
            $"Task deleted (ID {id})");
    }
}