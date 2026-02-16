namespace ConsoleApp11;

public class Order
{
    public int Id;
    public string ProductName;
    public int Count;
    public double Price;

    public Order(int id, string productName, int count, double price)
    {
        Id = id;
        ProductName = productName;
        Count = count;
        Price = price;
    }

    public Order (int id, string productName, double price)
    {   Id = id;
        ProductName = productName;
        Price = price;
        Count = 1;
    }
    public virtual double GetTotalPrice()
    {
        return Price * Count;
    } 
    public void IncreaseCount(int n=1)
    {
        Count =+ n;
    }
    public void IncreaseCount()
    {
        Count++;
    }

    public void ChangePrice(double newPrice, out double diff)
    {
        diff = newPrice - Price;
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"Order ID: {Id}\nOrder: {ProductName}\nCount: {Count}\nPrice: {Price} AZN\nTotal Amount: {GetTotalPrice()} AZN";    }
    
}