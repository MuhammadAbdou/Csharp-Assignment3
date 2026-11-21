using System;
using System.Text;

namespace Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Q01 ----------
            {
                Console.WriteLine("--- Q01 ---");
                string title = "clean code";
                string upperTitle = title.ToUpper();
                Console.WriteLine(title);
                Console.WriteLine(upperTitle);
            }

            // ---------- Q02 ----------
            {
                Console.WriteLine("--- Q02 ---");
                string a = "Clean Code";
                string b = "Clean Code";
                Console.WriteLine(ReferenceEquals(a, b));
            }

            // ---------- Q03 ----------
            {
                Console.WriteLine("--- Q03 ---");
                StringBuilder sb = new StringBuilder();
                sb.Append("Book List");
                sb.Append(" - Updated");
                Console.WriteLine(sb);

                // ---------- Q04 ----------
                Console.WriteLine("--- Q04 ---");
                sb.Replace("Book List", "Library");
                Console.WriteLine(sb);
            }

            // ---------- Q05 ----------
            {
                Console.WriteLine("--- Q05 ---");
                string title = "Clean Code";
                int pages = 464;
                string sentence = "Book: " + title + ", Pages: " + pages;
                Console.WriteLine(sentence);
            }

            // ---------- Q06 ----------
            {
                Console.WriteLine("--- Q06 ---");
                string title = "Clean Code";
                int pages = 464;
                string sentence = $"Book: {title}, Pages: {pages}";
                Console.WriteLine(sentence);
            }

            // ---------- Q07 ----------
            {
                Console.WriteLine("--- Q07 ---");
                string title = "Clean Code";
                int pages = 464;
                string sentence = string.Format("Book: {0}, Pages: {1}", title, pages);
                Console.WriteLine(sentence);
            }

            // ---------- Q08 ----------
            {
                Console.WriteLine("--- Q08 ---");
                int pages = 464;
                if (pages > 300)
                {
                    Console.WriteLine("Long Book");
                }
                else
                {
                    Console.WriteLine("Short Book");
                }
            }

            // ---------- Q09 ----------
            {
                Console.WriteLine("--- Q09 ---");
                int pages = 464;
                bool isAvailable = true;
                if (pages > 300 && isAvailable)
                {
                    Console.WriteLine("You can borrow this book");
                }
            }

            // ---------- Q10 ----------
            {
                Console.WriteLine("--- Q10 ---");
                string title = "Refactoring";
                switch (title)
                {
                    case "Clean Code":
                        Console.WriteLine("Great choice!");
                        break;
                    case "Refactoring":
                        Console.WriteLine("Nice pick!");
                        break;
                    default:
                        Console.WriteLine("Never heard of it");
                        break;
                }
            }

            // ---------- Q11 ----------
            {
                Console.WriteLine("--- Q11 ---");
                int pages = 464;
                string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
                Console.WriteLine(sizeLabel);
            }

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            // ---------- Q12 ----------
            {
                Console.WriteLine("--- Q12 ---");
                for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i]}");
                }
            }

            // ---------- Q13 ----------
            {
                Console.WriteLine("--- Q13 ---");
                int i = 0;
                while (i < books.Length)
                {
                    Console.WriteLine(books[i]);
                    i++;
                }
            }

            // ---------- Q14 ----------
            {
                Console.WriteLine("--- Q14 ---");
                int count = 0;
                do
                {
                    Console.WriteLine("Checking book...");
                    count++;
                } while (count < 3);
            }

            // ---------- Q15 ----------
            {
                Console.WriteLine("--- Q15 ---");
                foreach (string book in books)
                {
                    Console.WriteLine(book);
                }
            }

            // ---------- Q16 ----------
            {
                Console.WriteLine("--- Q16 ---");
                foreach (string book in books)
                {
                    if (book == "Refactoring")
                    {
                        break;
                    }
                    Console.WriteLine(book);
                }
            }

            // ---------- Q17 ----------
            {
                Console.WriteLine("--- Q17 ---");
                foreach (string book in books)
                {
                    if (book == "The Pragmatic Programmer")
                    {
                        continue;
                    }
                    Console.WriteLine(book);
                }
            }

            // ---------- Q18 ----------
            {
                Console.WriteLine("--- Q18 ---");
                PrintFirstBook(books);

                string[] emptyBooks = { };
                PrintFirstBook(emptyBooks);
            }
        }

        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }
    }
}