namespace ConsoleApp11;
public class OnlineOrder : Order
{
    public double Distance;
    
    public OnlineOrder(int id, string productName, double price, int count, double distance) 
        : base(id, productName, count, price)
    {
        Distance = distance;
    }
    public double GetDeliveryFee()
    {
        return Math.Ceiling(Distance / 5) * 2;
    }

    public void ShowDetailedInfo()
    {
        string info = base.ToString(); 

        info += $"\nDistance: {Distance} Km";
        info += $"\nDelivery: {GetDeliveryFee()} AZN";
        info += $"\nTotal Price with Delivery Fee: {GetTotalPrice() + GetDeliveryFee()} AZN";
        Console.WriteLine(info);
    }
}