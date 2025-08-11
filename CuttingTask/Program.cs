namespace cuttingTask;

public class Program
{
    public static void Main()
    {
        var tasks = new TaskReader(Directory.GetFiles("Task1", "*.txt")).GetTasks();
        List<IPlanner> standartOneStepPlanners = tasks.Select(task => new OneStepPlaner(task, new GreedyAlgorithm(), new DescendingPermutation()) as IPlanner)
            .ToList();
        List<IPlanner> originalOneStepPlanners = tasks.Select(task => new OneStepPlaner(task, new GreedyAlgorithm(), new HalfRandomPermutation(0.5f)) as IPlanner)
            .ToList();
        List<IPlanner> standartIterationPlanners = tasks.Select(task => new IterationPlanner(task, new GreedyAlgorithm(), new RandomPermutationArray(task.Count)) as IPlanner)
            .ToList();
        List<IPlanner> originalIterationPlanners = tasks.Select(task => new IterationPlanner(task, new GreedyAlgorithm(), new HalfRandomPermutationArray(task.Count, tasks.Count)) as IPlanner)
            .ToList();

        PlaneAll(standartOneStepPlanners);
        Print(standartOneStepPlanners);

        PlaneAll(originalOneStepPlanners);
        Print(originalOneStepPlanners);

        PlaneAll(standartIterationPlanners);
        Print(standartIterationPlanners);

        PlaneAll(originalIterationPlanners);
        Print(originalIterationPlanners);

    }

    private static void Print(List<IPlanner> planners)
    {
        for (int i = 0; i < planners.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {planners[i].CountOrders} | {planners[i].Deviation}");

        }
        Console.WriteLine("---------------------");
        Console.WriteLine(SumAccuraty(planners));
        Console.WriteLine();

    }

    private static void PlaneAll(List<IPlanner> planners) => planners.ForEach(planner => planner.Plane());
    private static float SumAccuraty(List<IPlanner> planners) => planners.Select(planer => planer.Deviation).Sum() / planners.Count;

}
