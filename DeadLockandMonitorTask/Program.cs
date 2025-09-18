
using System;
using System.Threading;


//DeadLock Task
class Program
{
    static void Main()
    {
        var accountA = new object(); // 0 -> -1
        var accountB = new object(); // 0 -> -1

        new Thread(() =>
        {
            lock (accountA)
            {
                Console.WriteLine("Thread 1 locked Account A");
                Thread.Sleep(500);
                lock (accountB)
                {
                    Console.WriteLine("Thread 1 locked Account B");
                    Console.WriteLine("Thread 1 transferring money A -> B");
                }
            }
        }).Start();

        new Thread(() =>
        {
            lock (accountB)
            {
                Console.WriteLine("Thread 2 locked Account B");
                Thread.Sleep(500);
                lock (accountA)
                {
                    Console.WriteLine("Thread 2 locked Account A");
                    Console.WriteLine("Thread 2 transferring money B -> A");
                }
            }
        }).Start();
    }
}




//Monitor Task

//class Program
//{
//    static object sync = new object();
//    static int TotalStudents = 0;

//    static void AddStudents()
//    {
//        for (int i = 0; i < 5; i++)
//        {
//            Monitor.Enter(sync); 
//            try
//            {
//                TotalStudents++;
//                Console.WriteLine($"{Thread.CurrentThread.Name} -> TotalStudents = {TotalStudents}");
//            }
//            finally
//            {
//                Monitor.Exit(sync); 
//            }
//            Thread.Sleep(100);
//        }
//    }

//    static void Main()
//    {
//        Thread t1 = new Thread(AddStudents) { Name = "Thread 1" };
//        Thread t2 = new Thread(AddStudents) { Name = "Thread 2" };

//        t1.Start();
//        t2.Start();

//        t1.Join();
//        t2.Join();

//        Console.WriteLine($"Final TotalStudents: {TotalStudents}");
//    }
//}

