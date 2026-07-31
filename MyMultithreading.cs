namespace DotNetDocker;

public class MyMultithreading
{
    private static int resourceAmount;
    private static object resourceLock = new object();

    public static void Testing()
    {
        for(int i = 0; i < 10; i++){
            ThreadPool.QueueUserWorkItem(DoWork);
        }
        while(true){}

        return;

        DedlockExample();

        return;

        Thread[] threads = new Thread[10];
        for(int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(AddResources);
        }
        for(int i = 0; i < threads.Length; i++)
        {
            threads[i].Start();
        }
        for(int i = 0; i < threads.Length; i++)
        {
            threads[i].Join();
        }
        Console.WriteLine("resourceAmount: " + resourceAmount);
        return;


        Thread workThread = new Thread(new ThreadStart(CalculatePathFinding));
        workThread.Start();

        for(int i = 0; i < 10; i++ )
        {
            Console.WriteLine("Main thread work..." + i);
            Thread.Sleep(500);
        }
        
        workThread.Join();

        System.Console.WriteLine("Main thread done");
    }

    private static void CalculatePathFinding()
    {
        Console.WriteLine("Calculate pathfinding...");
        for(int i = 0; i < 10; i++ )
        {
            Console.WriteLine("Calculating pathfinding..." + i);
            Thread.Sleep(600);
        }
        // Thread.Sleep(3000);
        Console.WriteLine("Pathfinding done!");
    }

    private static void AddResources()
    {
        for(int i = 0; i< 10000; i++)
        {
            lock(resourceLock) {
                int tmpResourceAmount = resourceAmount;
                tmpResourceAmount++;
                resourceAmount = tmpResourceAmount;
            }
        }
    }

    private static void DoWork(object obj)
    {
        Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " started");
        Thread.Sleep(500);
        Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " finished");
    }

    public static void DedlockExample()
    {
        object lock1 = new object();
        object lock2 = new object();

        Thread thread1 = new Thread(() =>
        {
            lock(lock1)
            {
                Thread.Sleep(100);
                lock(lock2)
                {
                    Console.WriteLine("Thread 1 got both locks");
                }
            }
        });

        Thread thread2 = new Thread(() =>
        {
            lock(lock2)
            {
                Thread.Sleep(100);
                lock (lock1)
                {
                    Console.WriteLine("Thread 2 got both locks");
                }
            }
        });

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();
    }
}
