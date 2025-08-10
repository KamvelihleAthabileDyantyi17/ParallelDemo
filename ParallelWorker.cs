using System;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelDemo
{
    public class ParallelWorker
    {
        public void RunParallel()
        {
            Console.WriteLine("Running with Parallel.For:");
            Parallel.For(0, 10, i =>
            {
                Console.WriteLine($"Task {i} is running");
                Thread.Sleep(200);
            });
        }

        public void RunRegular()
        {
            Console.WriteLine("Running with regular for loop:");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Task {i} is running");
                Thread.Sleep(200);
            }
        }
    }
}
