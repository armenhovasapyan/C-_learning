using System.Reflection;
using System.Runtime.InteropServices;

namespace DotNetDocker;

public class MyReflection
{
    public static void Testing()
    {
        MyClass myClass = new MyClass();
        myClass.MyFunc();

        MethodInfo methodInfo = typeof(MyClass).GetMethod("MyFunc");
        methodInfo.Invoke(myClass, new object[]{});

        Console.WriteLine();
        Type type = typeof(MyClass).GetNestedType("MyNestedclass");
        Console.WriteLine(type);

        Console.WriteLine();
        foreach(Type type2 in typeof(MyClass).GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Static)) Console.WriteLine(type2);

        Console.WriteLine();
        MethodInfo methodInfo1 = type.GetMethod("MyFunction");
        methodInfo1.Invoke(new MyClass.MyNestedclass(), new object[]{ 10 });
        
        Console.WriteLine();
        object typeObject = Activator.CreateInstance(type);
        MethodInfo typeInfo = type.GetMethod("MyFunction2", BindingFlags.NonPublic | BindingFlags.Instance);
        typeInfo.Invoke(typeObject, new object[]{ 56 });
    }

    public class MyClass
    {
        public class MyNestedclass
        {
            public void MyFunction(int i)
            {
                Console.WriteLine("MyNestedclass - MyFunction with param: " + i);
            }

            private void MyFunction2(int i)
            {
                Console.WriteLine("Called Private method MyFunction2 with param: " + i);
            }  
        }

        public class MyNestedclass2 {}
        public class MyNestedclass3 {}

        private class MyNestedclass4 {}

        public void MyFunc()
        {
            Console.WriteLine("MyClass - MyFunc");
        }
    }
}
