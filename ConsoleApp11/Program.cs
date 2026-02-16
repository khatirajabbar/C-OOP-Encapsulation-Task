using System.Xml.Schema;

namespace ConsoleApp11;
class Program
{
    static void Main()
    {
        /*Order order1 = new Order(1, "Phone", 3, 2000);
        
        double diff;
        order1.ChangePrice(2500, out diff);
        
        Console.WriteLine($"Price Differance: {diff} AZN");
        Console.WriteLine(order1.ToString());
        
        Console.WriteLine("--------------------------");
        
        OnlineOrder online1 = new OnlineOrder(2, "Headphones", 50, 1, 12);
        online1.ShowDetailedInfo();*/

        Student student1 = new Student("Khatira",25,100);
        student1.Surname = "Jabarli";
        student1.GroupNo="W634";
        student1.FullName();

    }
}