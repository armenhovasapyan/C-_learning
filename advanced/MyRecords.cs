namespace DotNetDocker;

public class MyRecords
{
    public static void Testing()
    {
        Person person = new Person("Code", "Monkey");
        Console.WriteLine(person);
        Person person1 = new ("Code", "Monkey");
        Console.WriteLine("person == person1 : {0}", person == person1);
        // person1.FirstName = "Hello"; error set 
        Person person2 = person1 with { LastName = "Gorilla" }; //non destructive mutation
        Console.WriteLine(person1);
        Console.WriteLine(person2);
    }

    // change to be record class as mutable(avoiding to do this)
    // public record C(string FirstName, string LastName)
    // {
    //     public string FirstName { get; set; } = FirstName;
    // };
    
    // public record class Person1(string FirstName, string LastName);
    
    // public record struct Person2(string FirstName, string LastName);

    public record Person(string FirstName, string LastName); // make imutable
    
    // || same code

    public class PersonClass
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
    }

    public record A(float Speed);

    public record B(string Name, float Speed) : A(Speed);
}
