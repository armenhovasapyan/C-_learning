namespace src {
    class Student {
        private Guid id;
        private string firstName;
        private string lastName;
        private DateTime dob;
        private string group;

        public Student(string firstName, string lastName)
        {
            id = new Guid();
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public Student(string firstName, string lastName, DateTime dob, string group): this(firstName, lastName)
        {
            this.dob = dob;
            this.group = group;
        }

        public Student(Student student)
        {
            id = new Guid();
            firstName = student.firstName;
            lastName = student.lastName;
            dob = student.dob;
            group = student.group;
        }

        public void SetDOB(DateTime dob)
        {
            this.dob = dob;
        }

        public void Print()
        {
            Console.WriteLine("Student details:");
            Console.WriteLine($"Id: {id}");
            Console.WriteLine($"First name: {firstName}");
            Console.WriteLine($"Last name: {lastName}");
            Console.WriteLine($"dob: {dob}");
            Console.WriteLine($"Group: {group ?? String.Empty}");
        }
    }
}