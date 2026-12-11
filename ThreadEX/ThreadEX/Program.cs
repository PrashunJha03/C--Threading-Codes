using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ThreadEX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t1 = new Thread(Hello);
            Thread t2 = new Thread(Bye);
            t1.Start();
            t2.Start();
        }
        static void Hello()
        {
            int i;
            for (i = 0; i < 10; i++)
            {
                //Thread.Sleep(1000);
                Console.WriteLine("Hello " + i + " Time");
            }
        }

        static void Bye()
        {
            int i;
            for (i = 0; i < 10; i++)
            {
                //Thread.Sleep(1000);
                Console.WriteLine("Bye " + i + " Time");

            }
        }
    }
}

