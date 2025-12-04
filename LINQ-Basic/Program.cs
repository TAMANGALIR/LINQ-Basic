using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Book class for filtering example
    public class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    // Student class for sorting example
    public class Student
    {
        public string Name { get; set; }
        public double GPA { get; set; } // optional
    }

    static void Main()
    {
        // 1. Selecting / Projection: Square numbers
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squaredNumbers = numbers.Select(n => n * n).ToList();

        Console.WriteLine("Squared numbers:");
        foreach (var sq in squaredNumbers)
        {
            Console.Write(sq + " ");
        }
        Console.WriteLine("\n");

        // 2. Filtering (Where): Premium books priced above 1000
        List<Book> books = new List<Book>
        {
            new Book { Title = "Introduction to Java", Price = 1300 },
            new Book { Title = "Python for Beginners", Price = 900 },
            new Book { Title = "Advanced C#", Price = 1600 },
            new Book { Title = "Web Development Basics", Price = 750 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000).ToList();

        Console.WriteLine("Premium Books (Price > Rs.1000):");
        foreach (var book in premiumBooks)
        {
            Console.WriteLine(book.Title + " - Rs." + book.Price);
        }
        Console.WriteLine();

        // 3. Sorting (OrderBy): Students alphabetically
        List<Student> students = new List<Student>
        {
            new Student { Name = "ALir" },
            new Student { Name = "Aagam" },
            new Student { Name = "Prajwal" },
            new Student { Name = "Kaushal" },
            new Student { Name = "Suhana" },
            new Student { Name = "Bhumika" },
            new Student { Name = "Kristi" },
            new Student { Name = "Sikshya" },
            new Student { Name = "Subarna" },
            new Student { Name = "Puja" }
        };

        var sortedStudents = students.OrderBy(s => s.Name).ToList();

        Console.WriteLine("Students sorted alphabetically:");
        foreach (var student in sortedStudents)
        {
            Console.WriteLine(student.Name);
        }
    }
}