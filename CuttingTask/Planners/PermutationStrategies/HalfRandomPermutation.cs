namespace cuttingTask;

public class HalfRandomPermutation (float scale) : IPermutationStrategy
{
    private readonly float _scale = scale;
    private readonly List<int> _permutation = [];
    private readonly Random _random = new ();

    public int[] Generate(int[] productsLengths)
    {
        _permutation.Clear();
        FillPermutation(GetBraskPoint(productsLengths.Length), [.. productsLengths.OrderByDescending(n => n)]);
        return [.. _permutation];

    }

    private int GetBraskPoint(int length) => Math.Round(length * _scale) > 0 
        ? (int)Math.Round(length * _scale) - 1
        : (int)Math.Round(length * _scale);

    private void FillPermutation(int breakPoint, int[] productsLengths)
    {
        _permutation.AddRange(productsLengths.Take(breakPoint));
        _permutation.AddRange(productsLengths.Skip(breakPoint).OrderBy(n => _random.Next()));

    }

}