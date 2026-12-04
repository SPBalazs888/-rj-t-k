using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Űrjáték
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch ora = Stopwatch.StartNew();


            long utolsoGyorsEsemeny = 0;

            long utolsoLassuEsemeny = 0;


            const int gyorsKozMs = 250;

            const int lassuKozMs = 1000;


            while (ora.ElapsedMilliseconds < 3000)

            {

                long most = ora.ElapsedMilliseconds;


                if (most - utolsoGyorsEsemeny >= gyorsKozMs)

                {

                    Console.Write(".");

                    utolsoGyorsEsemeny = most;

                }


                if (most - utolsoLassuEsemeny >= lassuKozMs)

                {

                    Console.Write(" [1 mp] ");

                    utolsoLassuEsemeny = most;

                }
            }
        }
    }
}
