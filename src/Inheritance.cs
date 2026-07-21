namespace src
{
    class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public void PrintName()
        {
            Console.WriteLine("First name: " + FirstName);
        }
    }

    class Students : Person
    {
        public void Learn()
        {
            Console.WriteLine("Student is learning");
        }
        
    }
}