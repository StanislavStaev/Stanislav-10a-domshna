using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum
{
    internal class Program
    {
        public enum TaskPriority
        {
            Low = 1,
            Medium = 2,
            High = 3
        }

        public class Task
        {
            public string Name { get; set; }
            public TaskPriority Priority { get; set; }
            public Task(string name, TaskPriority priority)
            {
                Name = name;
                Priority = priority;
            }
        }   
            public static void Main()
            {
                List<Task> tasks = new List<Task>();
                Task task1 = new Task("kupi produkti", TaskPriority.Medium);
                Task task2 = new Task("napravi proekt", TaskPriority.High);
                Task task3 = new Task("gledaj TV", TaskPriority.Low);
                tasks.Add(task1);
                tasks.Add(task2);
                tasks.Add(task3);
                Console.WriteLine("Tasks by priority:");
                foreach (Task task in tasks)
                {
                    Console.WriteLine($"{task.Name} - {task.Priority}");
                }
            }
        }
    }

