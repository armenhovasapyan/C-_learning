namespace DotNetDocker;

public static class TransformExtension
{
    public static void MoveRight(this MyExtensions.MyTransform myTransform, int amount)
    {
        myTransform.x += amount;
        myTransform.y = 0;
        Console.WriteLine("TransformExtension -> MoveRight called with args: {0}", amount);
    }

    public static bool IsTrue(this bool b)
    {
        return b;
    }
}

public class MyExtensions
{
    public static void Testing()
    {
        MyTransform myTransform = new MyTransform();
        myTransform.MoveRight(10);

        myTransform.MoveRight(15);
        TransformExtension.MoveRight(myTransform, 20);

        bool b = false;
        b.IsTrue();
    }

    public class MyTransform
    {
        public int x;

        public int y;

        // public void MoveRight()
        // {
        //     x += 10;
        //     y = 0;
        //     Console.WriteLine("MyTransform -> MoveRight called");
        // }
    }
}
