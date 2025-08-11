namespace cuttingTask;

public class RandomPermutationArray(int count) : IPermutationArrayStrategy
{
    private readonly int _count = count;
    private readonly List<int[]> _indexesPermutations = [];
    private readonly Random _random = new();

    public int[][] Generate(int[] productsLengths)
    {
        int counter = _count;
        while (counter > 0)
        {
            if (TryAddPermutation([.. Enumerable.Range(0, productsLengths.Length).OrderBy(n => _random.Next())]))
            {
                counter--;

            }

        }
        return _indexesPermutations.Select(indexesPermutation => indexesPermutation.Select(index => productsLengths[index])
                    .ToArray())
            .ToArray();

    }

    private bool TryAddPermutation(int[] newIndexesPermutation)
    {
        foreach (var indexesPermutation in _indexesPermutations)
        {
            if (Enumerable.SequenceEqual(indexesPermutation, newIndexesPermutation)) return false;

        }
        _indexesPermutations.Add(newIndexesPermutation);
        return true;

    }

}
