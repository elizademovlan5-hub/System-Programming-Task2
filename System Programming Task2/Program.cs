using System;
using System.Threading;

namespace SystemProgrammingTask2;
public class Program
{
    static void Main()
    {
        Console.WriteLine("File secin :");
        Console.WriteLine("1. file 1 Foreground thread");
        Console.WriteLine("2. file 2 Background thread");
        Console.WriteLine("3. file 3 Foreground thread");
        Console.WriteLine("exit");

        while (true)
        {
            string input = Console.ReadLine();
            if (input == "Cixis : ")
                break;

            switch (input)
            {
                case "1":
                    Thread foregroundThread1 = new Thread(() => ProcessFile("file1"));
                    foregroundThread1.IsBackground = false; 
                    foregroundThread1.Start();
                    break;
                case "2":
                    Thread backgroundThread2 = new Thread(() => ProcessFile("file2"));
                    backgroundThread2.IsBackground = true; 
                    backgroundThread2.Start();
                    break;
                case "3":
                    Thread foregroundThread3 = new Thread(() => ProcessFile("file3"));
                    foregroundThread3.IsBackground = false; 
                    foregroundThread3.Start();
                    break;
                default:
                    Console.WriteLine("Yenide daxil edin. : ");
                    break;
            }
        }
    }

    static void ProcessFile(string fileName)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{fileName} process Movlan Elizade {i}");
            Thread.Sleep(500); 
        }
        Console.WriteLine($"{fileName} Qutardi : ");
    }
}