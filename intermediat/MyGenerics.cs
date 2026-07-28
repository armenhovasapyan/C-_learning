namespace DotNetDocker;

public class MyGenerics
{
    public static void Testing()
    {
        MyList<int> myList1 = new MyList<int>();
        myList1.field = 5;
        Console.WriteLine(myList1.MyFunction());

        MyList<bool> myList2 = new MyList<bool>();
        myList2.field = false;
        Console.WriteLine(myList1.MyFunction());

        MyStruct<int> myStruct = new MyStruct<int>();
        myStruct.field = 10;

        MyList2<MyList<int>> myClass2 = new MyList2<MyList<int>>();
        Console.WriteLine(myClass2.MyFunction() == null);

        MyList3<MyList<int>> myClass3 = new MyList3<MyList<int>>();
        Console.WriteLine((myClass3.MyFunction()).GetType());

        Inventory<Gold> goldInventory = new Inventory<Gold>();
        Inventory<Wood> woodInventory = new Inventory<Wood>();

        //goldInventory.Add(new Wood()); // Throw an error

    }

    public static void MyFunc1<T>(T t)
    {
        
    }

    public static void MyFunc2<T>(T t) where T: class
    {
        
    }

    private static void GetAttackable<TAttackable, TDefendable>(TAttackable attackabel, TDefendable defendable)
     where TAttackable : IAttackable where TDefendable : IDefendable
    {
        attackabel.GetAttackable();
        defendable.GetDefensePoints();
    }

    private interface IAttackable
    {
        public int GetAttackable();
    }

    private interface IDefendable
    {
        public int GetDefensePoints();
    }
}

public class MyList<T>
{
    public T field;

    public T MyFunction()
    {
        return default;
    }
}

public class MyList2<T> where T : class
{
    public T field;

    public T MyFunction()
    {
        return null;
    }
}

public class MyList3<T> where T: class, new()
{
    public T field;

    public T MyFunction()
    {
        return new T();
    }
}

public struct MyStruct<T>
{
    public T field;
}

public interface IMyInterface<T>
{
    public T IMyFunction(); 
}

public class Gold
{
    
}

public class Wood
{
    
}

public class Inventory<T>
{
    public void Add(T t)
    {
        
    }
}

