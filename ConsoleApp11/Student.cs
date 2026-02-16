namespace ConsoleApp11;

public class Student : Person
{
    private int _point;
    private string _groupNo;
    
    public string GroupNo
    {
        get
        {
            return _groupNo;
        }
        set
        {
            if (value.Length != 4)
            {
                Console.WriteLine($"GroupNo must be 4 characters long!");
                return;
            }

            if (!Char.IsUpper(value[0]))
            {
                Console.WriteLine($"Your group name should start with a uppercase letter!");
                return;
            }

            for (int i = 1; i < value.Length; i++)
            {
                if (!Char.IsDigit(value[i]))
                {
                    Console.WriteLine($"Your group name should have 3 digits!");
                    return;
                }
            }
            
            _groupNo = value;
        }
    }
    public int Point {
        get
        {
            return _point;
        }
        set
        {
            if (value > 100 || value < 0)
            {
                Console.WriteLine("Invalid point");
                return;
            }
            _point = value;
        } 
    }
    public Student(string name, int age, int point) : base(name, age)
    {
        Point = point;
    }

    override public void FullName()
    {
        Console.WriteLine($"Full Name: {Name.Trim()} {Surname.Trim()} \nGroup Number: {_groupNo}");
        
    }

    
    
}