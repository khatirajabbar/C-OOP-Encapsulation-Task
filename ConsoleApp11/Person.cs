namespace ConsoleApp11;

public class Person
{
    private string _name;
    private string _surname;
    
    public string Name {
        get
        {
            return _name;
        }
         set
         {
             if (!char.IsUpper(value[0]))
             {
                 Console.WriteLine($"{value} is not a valid name");
                 return;
             }

             if (value.Length < 3 || value.Length > 30)
             {
                 Console.WriteLine($"{value} is not a valid name");
                 return;
             }
             _name = value;
         }
    }
    public string Surname { 
        get
        {
            return _surname;
        }
        set
        {
            if (!char.IsUpper(value[0]))
            {
                Console.WriteLine($"{value} is not a valid surname");
                return;
            }

            if (value.Length < 3 || value.Length > 35)
            {
                Console.WriteLine($"{value} is not a valid surname");
                return;
            }
            _surname = value;
        } 
    }
    public int Age;

    public Person(string name, int age)
    {
        Name = name; 
        Age = age;
    }
    
    public virtual void FullName()
    {
        Console.WriteLine($"Full Name: {Name.Trim()} {Surname.Trim()}");
    }
    
}