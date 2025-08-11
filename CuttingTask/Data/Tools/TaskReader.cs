namespace cuttingTask;

public class TaskReader(string[] filesNames)
{
    private readonly string[] _filesNames = filesNames;
    
    public List<Task> GetTasks() => _filesNames.Select(ParseData)
        .Select(GenerateTask)
        .ToList();

    private IEnumerable<int> ParseData (string fileName) => File.ReadAllText(fileName)
        .Split(' ')
        .Select(int.Parse);
    private Task GenerateTask(IEnumerable<int> data) => new(data.First(), data.Skip(1).ToArray());

}
