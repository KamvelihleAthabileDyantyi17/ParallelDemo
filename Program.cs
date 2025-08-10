using System;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelDemo
{
   public class Program
    {
        static void Main(string[] args)
        {
            ParallelWorker worker = new ParallelWorker();
            worker.RunParallel();
            worker.RunRegular();
        }
    }
}
