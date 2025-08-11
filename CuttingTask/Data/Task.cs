namespace cuttingTask;

public class Task(int maxLength, int[] productsLengths)
{
    public int MaxLength => maxLength;
    public int[] ProductsLengths => (int[])productsLengths.Clone();
    public int Count => productsLengths.Length;
    public float LowerGrade => productsLengths.Sum() / MaxLength;

}