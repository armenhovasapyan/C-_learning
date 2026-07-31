using System.Runtime.InteropServices;

namespace DotNetDocker;

public class MySyzeOf
{
    public static void Testing()
    {
        // int i = 5;
        Console.WriteLine(sizeof(int));
        // Console.WriteLine(Marshal.SizeOf(Player));
    }

    public struct MyStruct
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    public class Player
    {
        public int speed;

        public bool IsGrounded()
        {
            return true;
        }

        public void SetSpeed(int s)
        {
            if(s == 0)
            {
                Console.WriteLine(nameof(speed) + " can't be 0");                
            } else {
                speed = s;
            }
        }
    }
}
