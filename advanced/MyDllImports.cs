using System.Runtime.InteropServices;

namespace DotNetDocker;

public class MyDllImports
{
    const string MATERIAL = "https://pinvoke.net/index.aspx";
    
    // [DllImport("user32.dll")]
    // static extern bool MessageBeep(uint uType);

    public static void Testing()
    {
        // MessageBeep(0);
    }
}
