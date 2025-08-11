namespace cuttingTask;

public interface ISearcher
{
    List<Order> Search(int maxLength, int[] permutation);

}
