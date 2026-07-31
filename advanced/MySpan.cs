namespace DotNetDocker;

public class MySpan
{
    public static void Testing()
    {
        int[] nums = new int[] { 5,2,8,7,4,1,3,9,2};
        Span<int> intSpan = new Span<int>(nums, 1, 6);
        intSpan.Sort();
        intSpan.Fill(0);

        foreach(int el in nums) Console.WriteLine(el);

        // ReadOnlySpan // same as Span but this is readonly you can't write Fill will not work

        string str = "56,58";
        ReadOnlySpan<char> strSpan = str;
        int num1 = int.Parse(strSpan.Slice(0, 2));
        int num2 = int.Parse(strSpan.Slice(3, 2));
        Console.WriteLine("Num1: {0}, Num2: {1}", num1, num2);
    }
}
