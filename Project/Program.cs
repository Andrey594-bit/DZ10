
using Project;
using System;
using System.Collections.Generic;
using System.IO;

namespace EventApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine(" Задача 1");
            RunTask1();
            Console.WriteLine();
            Console.WriteLine("Задача 2");
            RunTask2();
        }

        static void RunTask1()
        {
            string baseDir = AppContext.BaseDirectory;
            string studentsFile = Path.Combine(baseDir, "Data", "students.txt");
            string eventsFile = Path.Combine(baseDir, "Data", "events.txt");

            Directory.CreateDirectory(Path.Combine(baseDir, "Data"));

            if (!File.Exists(studentsFile))
            {
                File.WriteAllLines(studentsFile, new string[]
                {
                    "Иванов Иван;ИС-21",
                    "Петров Петр;ИС-21",
                    "Сидоров Сидор;ИС-21",
                    "Кузнецов Алексей;ИС-22",
                    "Смирнова Анна;ИС-22",
                    "Волков Дмитрий;ИС-22",
                    "Морозова Ольга;ИС-23",
                    "Новиков Артем;ИС-23"
                });
            }

            StudentRepository repo = new StudentRepository();
            repo.LoadFromFile(studentsFile);

            Console.WriteLine($"Загружено студентов: {repo.Students.Count}, групп: {repo.Groups.Count}");
            foreach (Group g in repo.Groups.Values)
            {
                Console.WriteLine("  " + g);
            }

            repo.MarkWantsToParticipate("Сидоров Сидор");

            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(eventName))
            {
                eventName = "Театральная постановка";
            }

            Console.Write("Дата мероприятия (dd.MM.yyyy): ");
            string dateStr = Console.ReadLine();
            DateTime date;
            if (!DateTime.TryParse(dateStr, out date))
            {
                date = new DateTime(2022, 11, 30);
            }

            Console.Write("Сколько человек от каждой группы: ");
            string perGroupStr = Console.ReadLine();
            int perGroup;
            if (!int.TryParse(perGroupStr, out perGroup))
            {
                perGroup = 3;
            }

            EventDrawer drawer = new EventDrawer();
            List<Student> selected = drawer.Draw(repo, perGroup);

            Console.WriteLine("Выбраны:");
            foreach (Student s in selected)
            {
                Console.WriteLine("  - " + s);
            }

            EventLogger logger = new EventLogger();
            logger.LogEvent(eventsFile, eventName, date, selected, repo);
            Console.WriteLine($"Записано в файл: {eventsFile}");
        }

        static void RunTask2()
        {
            HobbyNotifier notifier = new HobbyNotifier();

            Person p1 = new Person("Анна");
            p1.AddHobby(new Hobby("сериал", "Наконец-то! Смотрю в день выхода!"));
            p1.AddHobby(new Hobby("концерт", "Беру билеты прямо сейчас!"));

            Person p2 = new Person("Борис");
            p2.AddHobby(new Hobby("футбол", "Смотрю матч с друзьями."));
            p2.AddHobby(new Hobby("концерт", "Пойду, если не будет дождя."));

            Person p3 = new Person("Виктория");
            p3.AddHobby(new Hobby("книги", "Заказываю новинку."));
            p3.AddHobby(new Hobby("сериал", "Жду весь сезон целиком."));

            notifier.AddPerson(p1);
            notifier.AddPerson(p2);
            notifier.AddPerson(p3);

            Console.WriteLine("Доступные события: сериал, концерт, футбол, книги");
            Console.Write("Введите событие: ");
            string eventName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(eventName))
            {
                eventName = "концерт";
            }

            List<string> reactions = notifier.Notify(eventName);
            if (reactions.Count == 0)
            {
                Console.WriteLine("Никто не интересуется этим событием.");
            }
            else
            {
                foreach (string r in reactions)
                {
                    Console.WriteLine(r);
                }
            }
        }
    }
}
