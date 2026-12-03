using System;

namespace TumakovLab1
{
    class Program
    {
        static void Main()
        {
            var factory = new BankAccountFactory();

            string acc1 = factory.CreateAccount("BG01", "Иванов И.И.", 1000m);
            string acc2 = factory.CreateAccount("BG02", "Петров П.П.");
            string acc3 = factory.CreateAccount("BG03");

            Console.WriteLine($"Создан счёт: {acc1}");
            Console.WriteLine($"Создан счёт: {acc2}");
            Console.WriteLine($"Создан счёт: {acc3}");
            Console.WriteLine($"Всего счетов: {factory.Count}");

            var acc = factory.GetAccount(acc1);
            acc.Deposit(500m);
            Console.WriteLine(acc);

            if (factory.CloseAccount(acc2))
                Console.WriteLine($"Счёт {acc2} закрыт.");
            Console.WriteLine($"Всего счетов после закрытия: {factory.Count}");


            int b1 = Creator.CreateBuild(30, 10, 120, 4);
            int b2 = Creator.CreateBuild(15, 5);
            int b3 = Creator.CreateBuild(9);
            int b4 = Creator.CreateBuild();

            Console.WriteLine($"Создано здание №{b1}");
            Console.WriteLine($"Создано здание №{b2}");
            Console.WriteLine($"Создано здание №{b3}");
            Console.WriteLine($"Создано здание №{b4}");
            Console.WriteLine($"Всего зданий: {Creator.Count}");

            Console.WriteLine(Creator.GetBuilding(b1));

            if (Creator.RemoveBuilding(b2))
                Console.WriteLine($"Здание №{b2} удалено.");
            Console.WriteLine($"Всего зданий после удаления: {Creator.Count}");
        }
    }
}
