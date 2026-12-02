using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace darpřítelekalkuliho1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Rekni operanda ? ");

            int vstup = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Rekni dalsiho operanda ?");

            int vstup2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("rekni opeartora");

            string vstup3 = Console.ReadLine();

            if (vstup3 == "+")
            {
                Console.WriteLine("Soucet: " + vstup + " + " + vstup2 + " = " + (vstup + vstup2));
            }
            else if (vstup3 == "-")
            {
                Console.WriteLine("Rozdil: " + vstup + " - " + vstup2 + " = " + (vstup - vstup2));
            }
            else if (vstup3 == "*")
            {
                Console.WriteLine("Soucin: " + vstup + " * " + vstup2 + " = " + (vstup * vstup2));
            }
            else if (vstup3 == "/")
            {
                Console.WriteLine("Podil: " + vstup + " / " + vstup2 + " = " + (vstup / vstup2));
            }
            else if (vstup3 == "%")
            {
                Console.WriteLine("Modulo: " + vstup + " % " + vstup2 + " = " + (vstup % vstup2));
            }
            Console.WriteLine("");
            }
        }
    }
