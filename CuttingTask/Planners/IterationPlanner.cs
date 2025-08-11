namespace cuttingTask;

public class IterationPlanner(Task task, ISearcher searcher, IPermutationArrayStrategy permutationStrategy) : IPlanner
{
    private readonly Task _task = task;
    private readonly ISearcher _searchStrategy = searcher;
    private readonly IPermutationArrayStrategy _permutationStrategy = permutationStrategy;
    private List<Order> _bestPlane = [];

    public int CountOrders => _bestPlane.Count;
    public float Deviation => (_bestPlane.Count - _task.LowerGrade) / _task.LowerGrade;

    public void Plane() => _permutationStrategy.Generate(_task.ProductsLengths)
        .ToList()
        .ForEach(permutation => UpdateBestPlane(_searchStrategy.Search(_task.MaxLength, permutation)));
    
    private void UpdateBestPlane(List<Order> plane)
    {
        if (_bestPlane.Count == 0 || _bestPlane.Count > plane.Count)
        {
            _bestPlane = [.. plane];

        }

    }

}
