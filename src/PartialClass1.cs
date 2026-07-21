namespace src {
    public partial class PartialClass
    {
        public partial string GetFullName()
        {
            return FirstName + " " + LastName;
        }

        public void PrintFullName()
        {
            Console.WriteLine("Full name: " + GetFullName());
        }
    }
}