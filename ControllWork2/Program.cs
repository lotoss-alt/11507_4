using System;
using System.Collections.Generic;

namespace ControllWork2
{
    public class Person { [Trimmed] public string Name { get; set; } = ""; public int Age { get; set; } }
    public class Document { [Trimmed] public string Title { get; set; } = ""; public int Pages { get; set; } }
    
    class Program
    {
        static void Main(string[] args)
        {
            var list = new List<object>
            {
                new Document { Title = "Salary", Pages = 15 },
                new Person { Name = "Vasya", Age = 10 },
                new Person { Name = "Petya", Age = 16 },
                new Document { Title = "Tutorial", Pages = 999 },
            };
            
            var processor = new ParallelProcessor();
            processor.Process(list);
            
            Console.WriteLine("\n После трансформации:");
            foreach (var item in list)
            {
                if (item is Person p) Console.WriteLine($"Person: '{p.Name}'");
                if (item is Document d) Console.WriteLine($"Document: '{d.Title}'");
            }
        }
    }
}