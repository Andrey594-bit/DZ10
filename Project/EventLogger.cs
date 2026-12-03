using Project;
using System;
using System.Collections.Generic;
using System.IO;

namespace Project
{
    public class EventLogger
    {
        public void LogEvent(string path, string eventName, DateTime date, List<Student> selected, StudentRepository repo)
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "");
            }

            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine($"Дата розыгрыша: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine($"Мероприятие: {eventName}");
                writer.WriteLine($"Дата проведения: {date:dd.MM.yyyy}");
                writer.WriteLine("Список выбранных студентов:");
                foreach (Student s in selected)
                {
                    writer.WriteLine($"  - {s.Name} (группа {s.Group})");
                    s.RegisterParticipation();
                }

                foreach (Student s in repo.Students)
                {
                    bool participated = false;
                    foreach (Student sel in selected)
                    {
                        if (ReferenceEquals(sel, s))
                        {
                            participated = true;
                            break;
                        }
                    }
                    if (!participated)
                    {
                        s.RegisterMissedEvent();
                    }
                }

                writer.WriteLine();
            }
        }
    }
}