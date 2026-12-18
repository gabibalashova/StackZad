using System.Reflection.Metadata;

namespace Printer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<Doc> documents = new Queue<Doc>();
            int choice;
            do
            {
                Console.WriteLine("1. Добавяне на документ");
                Console.WriteLine("2. Отпечатване на следващия документ");
                Console.WriteLine("3. Показване на следващия документ");
                Console.WriteLine("4. Показване на всички чакащи документи");
                Console.WriteLine("5. Общ брой чакащи страници");
                Console.WriteLine("0. Изход");
                Console.Write("Choose option: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Name of document: ");
                        string name = Console.ReadLine();

                        Console.Write("Pages count: ");
                        int pages = int.Parse(Console.ReadLine());

                        if (pages <= 0)
                        {
                            Console.WriteLine("Invalid number of pages");
                            break;
                        }

                        Doc doc = new Doc(name, pages);
                        documents.Enqueue(doc);

                        Console.WriteLine("The document has been added for printing");
                        break;

                    case 2:
                        if (documents.Count == 0)
                        {
                            Console.WriteLine("No documents to print");
                        }
                        else
                        {
                            Doc printed = documents.Dequeue();
                            Console.WriteLine($"Printing: {printed.Name}");
                            Console.WriteLine($"Count of pages: {printed.Pages}");
                        }
                        break;

                    case 3:
                        if (documents.Count == 0)
                        {
                            Console.WriteLine("No pending documents");
                        }
                        else
                        {
                            Doc next = documents.Peek();
                            Console.WriteLine($"Next document: {next.Name}");
                            Console.WriteLine($"Count of pages: {next.Pages}");
                        }
                        break;

                    case 4:
                        if (documents.Count == 0)
                        {
                            Console.WriteLine("No pending documents");
                        }
                        else
                        {
                            Console.WriteLine("Pending documents: ");
                            foreach (Doc d in documents)
                            {
                                Console.WriteLine($"Document: {d.Name} - {d.Pages} pages");
                            }
                        }
                        break;

                    case 5:
                        int totalPages = 0;
                        foreach (Doc item in documents)
                        {
                            totalPages += item.Pages;
                        }
                        Console.WriteLine($"Total number of pending pages: {totalPages}");
                        break;

                    case 0:
                        Console.WriteLine("The program has ended");
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            } while (choice != 0);
        }
    }
}
