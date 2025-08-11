namespace cuttingTask;

public class GreedyAlgorithm : ISearcher
{
    private readonly List<Order> _orders = [];

    public List<Order> Search(int maxLength, int[] permutation)
    {
        _orders.Clear();
        for (int i = 0; i < permutation.Length; i++)
        {
            if (AddProductToOrders(i, permutation[i])) continue;
            _orders.Add(new(maxLength, i, permutation[i]));

        }
        return _orders;

    }

    private bool AddProductToOrders(int productIndex, int productLength)
    {
        foreach (var order in _orders)
        {
            if (order.TryAddProduct(productIndex, productLength)) return true;

        }
        return false;

    }

}
