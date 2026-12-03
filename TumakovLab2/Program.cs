
using System;
using TumakovLab2;

namespace TumakovLab2
{
    class Program
    {
        static void Main()
        {
            var factory = new BankAccountFactory();

            string a1 = factory.CreateAccount("BG01", "Иванов И.И.", 1000m);
            string a2 = factory.CreateAccount("BG02", "Петров П.П.", 1000m);
            string a3 = factory.CreateAccount("BG01", "Иванов И.И.", 1000m);

            BankAccount acc1 = factory.GetAccount(a1);
            BankAccount acc2 = factory.GetAccount(a2);
            BankAccount acc3 = factory.GetAccount(a3);

            Console.WriteLine("acc1: " + acc1.ToString());
            Console.WriteLine("acc2: " + acc2.ToString());
            Console.WriteLine("acc3: " + acc3.ToString());

            if (acc1 == acc2)
            {
                Console.WriteLine("acc1 == acc2: true");
            }
            else
            {
                Console.WriteLine("acc1 == acc2: false");
            }

            if (acc1 != acc2)
            {
                Console.WriteLine("acc1 != acc2: true");
            }
            else
            {
                Console.WriteLine("acc1 != acc2: false");
            }

            if (acc1.Equals(acc3))
            {
                Console.WriteLine("acc1.Equals(acc3): true");
            }
            else
            {
                Console.WriteLine("acc1.Equals(acc3): false");
            }

            Console.WriteLine($"acc1.GetHashCode(): {acc1.GetHashCode()}");
            Console.WriteLine($"acc2.GetHashCode(): {acc2.GetHashCode()}");
            Console.WriteLine($"acc3.GetHashCode(): {acc3.GetHashCode()}");


          
        }

    }
}