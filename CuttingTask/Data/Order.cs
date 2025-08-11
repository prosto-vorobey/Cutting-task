namespace cuttingTask;

public class Order(int maxLength)
{
    private int _leftLength = maxLength;
    private readonly Dictionary<int, int> _products = [];

    public Order(int rodLength, int firstProductIndex, int firstProductLength) : this(rodLength)
    {
        _products.Add(firstProductIndex, firstProductLength);
        _leftLength -= firstProductLength;

    }

    public bool TryAddProduct(int index, int length)
    {
        if (length > _leftLength || _products.ContainsKey(index)) return false;
        _products.Add(index, length);
        _leftLength -= length;
        return true;

    }

}
