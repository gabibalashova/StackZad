using System.Collections.Generic;

namespace TechnicalCentre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> normalRequests = new Queue<string>();
            Stack<string> urgentRequests = new Stack<string>();
            int choice;

            do
            {
                Console.WriteLine("1. Добавяне на обикновена заявка");
                Console.WriteLine("2. Добавяне на спешна заявка");
                Console.WriteLine("3. Обслужване на заявка");
                Console.WriteLine("4. Показване на всички заявки");
                Console.WriteLine("0. Изход");

                Console.Write("Choose option: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Description of request: ");
                        string normal = Console.ReadLine();
                        normalRequests.Enqueue(normal);

                        Console.WriteLine("An ordinary request has been added");
                        break;

                    case 2:
                        Console.Write("Description of the urgent request: ");
                        string urgent = Console.ReadLine();

                        urgentRequests.Push(urgent);
                        Console.WriteLine("An urgent request has been added");
                        break;

                    case 3:
                        if (urgentRequests.Count > 0)
                        {
                            string request = urgentRequests.Pop();
                            Console.WriteLine($"Service for URGENT requests: {request}");
                        }
                        else if (normalRequests.Count > 0)
                        {
                            string request = normalRequests.Dequeue();
                            Console.WriteLine($"Service for normal requests: {request}");
                        }
                        else
                        {
                            Console.WriteLine("No service requests");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nUrgent requests: ");

                        if (urgentRequests.Count == 0)
                        {
                            Console.WriteLine("No urgent requests");
                        }
                        else
                        {
                            foreach (string item in urgentRequests)
                            {
                                Console.WriteLine(item);
                            }
                        }
                        Console.WriteLine("\nOrdinary/normal requests: ");

                        if (normalRequests.Count == 0)
                        {
                            Console.WriteLine("There are no requests");
                        }
                        else
                        {
                            foreach (string item in normalRequests)
                            {
                                Console.WriteLine(item);
                            }
                        }
                        break;

                    case 0:
                        Console.WriteLine("End of rogram");
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            } while (choice != 0);
        }
    }
}
