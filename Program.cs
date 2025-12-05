using System;
using System.Collections.Generic;

namespace TaskItemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<TaskItem> tasks = new();
            int id = 1;
            bool running = true;

            while (running)
            {
                Console.WriteLine("1. Add | 2. List | 3. Complete | 4. Exit");

                string? choice = Console.ReadLine();
                if (choice == null) continue;

                switch (choice)
                {
                    case "1":
                        Console.Write("Title: ");
                        string? inputTitle = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(inputTitle))
                        {
                            Console.WriteLine("Title cannot be empty!");
                            break;
                        }

                        tasks.Add(new TaskItem
                        {
                            Id = id++,
                            Title = inputTitle
                        });
                        break;

                    case "2":
                        foreach (var t in tasks)
                        {
                            Console.WriteLine($"{t.Id}. {t.Title} - {(t.IsCompleted ? "Done" : "Pending")}");
                        }
                        break;

                    case "3":
                        Console.Write("Enter ID: ");
                        string? idInput = Console.ReadLine();

                        if (!int.TryParse(idInput, out int markId))
                        {
                            Console.WriteLine("Invalid ID!");
                            break;
                        }

                        tasks.Find(t => t.Id == markId)?.MarkComplete();
                        break;

                    case "4":
                        running = false;
                        break;
                }
            }
        }
    }
}
