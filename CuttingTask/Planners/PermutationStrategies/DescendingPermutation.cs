namespace cuttingTask;

public class DescendingPermutation : IPermutationStrategy
{
    public int[] Generate(int[] productsLengths) => [.. productsLengths.OrderByDescending(n => n)];

}
