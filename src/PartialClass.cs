namespace src {
    public partial class PartialClass
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public PartialClass(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public partial string GetFullName();
    }
}