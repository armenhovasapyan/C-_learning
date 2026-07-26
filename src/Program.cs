namespace src;

class Program {
    static void Main(string[] args)
    {
        // int[] numbers = { 1, -1, 5, 10, -7, 8 };
        // AsimpleQuery(numbers);

        // SelectingValues(numbers);

        // string[] strs = { ".com", ".net", "amigo.net" };
        // SelectingValues(strs);

        // int[] numbers = { 10, -19, 5, -10, -7, 8 };
        // SortingQuery(numbers);

        // Account[] accounts = {
        //     new Account("Jo1", "Jo1", 100.23, "123k"),
        //     new Account("Jo2", "Jo2", 110.23, "124k"),
        //     new Account("Jo3", "Jo3", 111.23, "125k"),
        //     new Account("Jo4", "Jo4", 111.11, "126k"),
        // };
        
        // GetInformation(accounts);

        // double[] doubles = {-10.1, 16.4, 5.1, 8.0, 7.9 };
        // SelectDemo(doubles);

        // EmailAddress[] address =
        // {
        //     new EmailAddress("joe1", "joe1@example.com"),
        //     new EmailAddress("joe2", "joe2@example.com"),
        //     new EmailAddress("joe3", "joe3@example.com"),
        //     new EmailAddress("joe4", "joe4@example.com")
        // };

        // SelectDemo(address);

        // ContactInfo[] contactInfos =
        // {
        //     new ContactInfo("joe1", "joe1@example.com", "123"),
        //     new ContactInfo("joe2", "joe2@example.com", "456"),
        //     new ContactInfo("joe3", "joe3@example.com", "789"),
        // };

        // RequestingObjects(contactInfos);


        // char[] chars1 = {'a', 'b', 'c'};
        // char[] chars2 = {'x', 'y', 'z'};
        // NestedOperator(chars1, chars2);


        // string[] strings =
        // {
        //     "google.com", "gmail.com", "calendar.net"
        // };

        // OperatorGroup(strings);

        // OperatorInto(strings);

        // string[] strs =
        // {
        //     "alpha", "beta"
        // };

        // OperatorLet(strs);


        Item[] items =
        {
            new Item("Item1", 10),
            new Item("Item2", 11),
            new Item("Item3", 12),
        };

        InStockStatus[] inStockStatuses =
        {
            new InStockStatus(10, true),
            new InStockStatus(11, false),
            new InStockStatus(12, true),
        };
        OperatorJoin(items, inStockStatuses);

    }

    static void AsimpleQuery(int[] nums)
    {
        var posNumbers = from n in nums where n > 0 select n;
        Console.WriteLine("Positive numbers");
        foreach(int el in posNumbers) Console.WriteLine(el + " ");
        Console.WriteLine();
    }

    static void SelectingValues(int[] nums)
    {
        var posNumbers = from n in nums where n > 0 where n < 10 select n;
        Console.WriteLine("Positive numbers greater then 0 less then 10");
        foreach(int el in posNumbers) Console.WriteLine(el + " ");
        Console.WriteLine();
    }

    static  void SelectingValues(string[] strs)
    {
        var netAddrs = from addr in strs where addr.Length > 4 && addr.EndsWith(".net", StringComparison.Ordinal) select addr;
        foreach(string el in netAddrs) Console.WriteLine(el + "");
        Console.WriteLine();
    }

    static void SortingQuery(int[] nums)
    {
        var posNums = from num in nums orderby num descending select num;
        Console.WriteLine("Sorting numbers by desceding");
        foreach(int el in posNums) Console.WriteLine(el + " ");
        Console.WriteLine();
    }

    static void GetInformation(Account[] accounts)
    {
        var accinfo = from account in accounts orderby account.LastName, account.FirstName, account.Balance select account;

        string s = "";
        foreach(Account account in accinfo)
        {
            if (s != account.FirstName)
            {
                Console.WriteLine();
                s = account.FirstName;
            }
            Console.WriteLine("{0}, {1} \t Account Number: {2}, {3,10:C}", account.LastName, account.FirstName, account.AccountNumber, account.Balance);
        }
        Console.WriteLine();
    }

    static void SelectDemo(double[] dnums)
    {
        var sqrRoots = from m in dnums where m > 0 select Math.Sqrt(m);

        foreach(double el in sqrRoots)
        {
             Console.WriteLine("{0:#.##}", el);
        }
        Console.WriteLine();    
    }

    static void SelectDemo(EmailAddress[] addresses)
    {
        var eAddrs = from addr in addresses select addr.Address;
        Console.WriteLine("Email address list: ");
        foreach(string eAddr in eAddrs) Console.WriteLine(" " + eAddr);
        Console.WriteLine();
    }

    static void RequestingObjects(ContactInfo[] contactInfos)
    {
        var emailList = from c in contactInfos select new EmailAddress(c.Name, c.Email);

        foreach(EmailAddress el in emailList) Console.WriteLine(" {0}, {1}", el.Name, el.Address);
        Console.WriteLine();
    }

    static void NestedOperator(char[] chrs, char[] chrs2)
    {
        var pris = from ch1 in chrs from ch2 in chrs2 select new CharPair(ch1, ch2);

        foreach(var p in pris) Console.WriteLine("{0} {1}", p.First, p.Second);
        Console.WriteLine();
    }

    static void OperatorGroup(string[] strs)
    {
        var strings = from s in strs where s.LastIndexOf('.') != -1 group s by s.Substring(s.LastIndexOf('.'));

        foreach(var el in strings) Console.WriteLine(" " + el.Key);
        Console.WriteLine();
    }

    static void OperatorInto(string[] strs)
    {
        var strings = from str in strs where str.LastIndexOf('.') != -1 group str by str.Substring(str.LastIndexOf('.')) into ws where ws.Count() > 1 select ws;

        foreach(var els in strings)
        {
            Console.WriteLine(els.Key);
            foreach(var el in els) Console.WriteLine("" + el);
        }
    }

    static void OperatorLet(string[] st)
    {
        var chrs = from chr in st 
                    let chArray = chr.ToCharArray() 
                    from ch in chArray
                    orderby ch
                    select ch;

        foreach(var el in chrs) Console.WriteLine(el + " ");
    }

    static void OperatorJoin(Item[] items, InStockStatus[] inStockStatuses)
    {
        var inStockList = from item in items
                            join entity in inStockStatuses
                            on item.ItemNumber equals entity.ItemNumber
                            select new Temp(item.Name, entity.InStock);

        foreach(var el in inStockList) Console.WriteLine("{0}\t{1}", el.Name, el.InStock);
    }
}

class Account
{
    public string FirstName { get; set; }
    
    public string LastName { get; set; }

    public double Balance { get; set; }

    public string AccountNumber { get; set; }

    public Account(string fn, string ln, double b, string an)
    {
        FirstName = fn;
        LastName = ln;
        Balance = b;
        AccountNumber = an;
    }
}

class EmailAddress
{
    public string Name { get; set; }

    public string Address { get; set; }

    public EmailAddress(string n, string a)
    {
        Name = n;
        Address = a;
    }
}

class ContactInfo
{
    public string Name { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public ContactInfo(string n, string e, string p)
    {
        Name = n;
        Email = e;
        Phone = p;
    }
}

class CharPair
{
    public char First { get; set; }

    public char Second { get; set; }

    public CharPair(char f, char s)
    {
        First = f;
        Second = s;
    }
}

class Item
{
    public string Name { get; set; }

    public int ItemNumber { get; set; }

    public Item( string n, int inum)
    {
        Name = n;
        ItemNumber = inum;
    }
}

class InStockStatus
{
    public int ItemNumber { get; set; }

    public bool InStock { get; set; }

    public InStockStatus(int inum, bool b)
    {
        ItemNumber = inum;
        InStock = b;
    }
}

class Temp
{
    public string Name { get; set; }

    public bool InStock { get; set; }

    public Temp(string n, bool b)
    {
        Name = n;
        InStock = b;
    }
}

