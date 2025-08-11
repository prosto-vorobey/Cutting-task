namespace cuttingTask;

public class HalfRandomPermutationArray(int stepCount, int generationCount) : IPermutationArrayStrategy
{
    private readonly int _stepCount = stepCount;
    private readonly int _generationCount = generationCount;
    private readonly List<int[]> _indexesPermutations = [];

    public int[][] Generate(int[] productsLengths)
    {
        _indexesPermutations.Clear();
        for (int i = 0; i < _stepCount; i++)
        {
            AddPermutations(new (i/(_stepCount-1f)), productsLengths);

        }
        return [.. _indexesPermutations];

    }

    private void AddPermutations(HalfRandomPermutation permutationCreater, int[] productsLengths)
    {
        for (int i = 0; i < _generationCount; i++)
        {
            _indexesPermutations.Add(permutationCreater.Generate(productsLengths));

        }

    }

}
