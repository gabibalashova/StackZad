namespace Concert
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tickets = 10;
            Queue<string> visitors = new Queue<string>();
            int choice;

            do
            {
                Console.WriteLine("1. Добавяне на посетител");
                Console.WriteLine("2. Обслужване на посетител");
                Console.WriteLine("3. Проверка на следващия посетител");
                Console.WriteLine("4. Брой чакащи посетители");
                Console.WriteLine("5. Проверка дали опашката е празна");
                Console.WriteLine("0. Изход");

                Console.Write("Choose option: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        if (tickets > 0)
                        {
                            Console.Write("Enter name: ");
                            string name = Console.ReadLine();
                            visitors.Enqueue(name);
                            Console.WriteLine($"Added: {name}");
                        }
                        else
                        {
                            Console.WriteLine("Not enough tickets");
                        }
                        break;

                    case 2:
                        if (visitors.Count > 0 && tickets > 0)
                        {
                            string served = visitors.Dequeue();
                            tickets--;
                            Console.WriteLine($"Served: {served}");
                            Console.WriteLine($"Оставащи билети: {tickets}");
                        }
                        else
                        {
                            Console.WriteLine("No waiting visitors");
                            Console.WriteLine($"Оставащи билети: {tickets}");
                        }
                        break;

                    case 3:
                        if (visitors.Count > 0)
                        {
                            Console.WriteLine($"Next: {visitors.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("No waiting visitors");
                        }
                        break;

                    case 4:
                        Console.WriteLine($"Waiting visitors: {visitors.Count}");
                        break;

                    case 5:
                        if (visitors.Count == 0)
                        {
                            Console.WriteLine("The queue is empty");
                        }
                        else
                        {
                            Console.WriteLine("The queue is NOT empty");
                        }
                        break;

                    case 0:
                        Console.WriteLine("End of program");
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            } while (choice != 0);
        }
    }
}
