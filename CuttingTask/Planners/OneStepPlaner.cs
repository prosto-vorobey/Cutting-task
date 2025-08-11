namespace cuttingTask;

public class OneStepPlaner(Task task, ISearcher searchStrategy, IPermutationStrategy permutationStrategy) : IPlanner
{
    private readonly Task _task = task;
    private readonly ISearcher _searchStrategy = searchStrategy;
    private readonly IPermutationStrategy _permutationStrategy = permutationStrategy;
    private List<Order> _plane = [];

    public int CountOrders => _plane.Count;
    public float Deviation => (_plane.Count - _task.LowerGrade) / _task.LowerGrade;

    public void Plane() => _plane = _searchStrategy.Search(_task.MaxLength, _permutationStrategy.Generate(_task.ProductsLengths));

}
