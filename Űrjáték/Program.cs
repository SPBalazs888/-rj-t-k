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
        static string[,] Space = new string[5, 5];
        static void SpaceVisual()
        {
            Console.Clear();
            for (int i = 0; i < Space.Length;i++)
            {
                for (int j = 0; j < Space.Length;j++)
                {
                    Console.Write("[ ]");
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            Stopwatch ora = Stopwatch.StartNew();


            long utolsoGyorsEsemeny = 0;

            const int gyorsKozMs = 300;


            while (ora.ElapsedMilliseconds < 3000)

            {

                long most = ora.ElapsedMilliseconds;


                if (most - utolsoGyorsEsemeny >= gyorsKozMs)

                {
                    SpaceVisual();

                    utolsoGyorsEsemeny = most;

                }
            }
        }
    }
}
