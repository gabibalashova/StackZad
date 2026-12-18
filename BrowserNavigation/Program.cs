namespace BrowserNavigation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string currentPage = "Начална страница";
            int choice;

            do
            {
                Console.WriteLine("1. Посещение на нова страница");
                Console.WriteLine("2. Back");
                Console.WriteLine("3. Forward");
                Console.WriteLine("4. Показване на текущата страница");
                Console.WriteLine("0. Изход");

                Console.Write("Choose option: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter address: ");
                        string newPage = Console.ReadLine();

                        backStack.Push(currentPage);
                        currentPage = newPage;
                        forwardStack.Clear();

                        Console.WriteLine($"Page visited: {currentPage}");
                        break;

                    case 2:
                        if (backStack.Count > 0)
                        {
                            forwardStack.Push(currentPage);
                            currentPage = backStack.Pop();
                            Console.WriteLine($"Back: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("No previous page");
                        }
                        break;

                    case 3:
                        if (forwardStack.Count > 0)
                        {
                            backStack.Push(currentPage);
                            currentPage = forwardStack.Pop();
                            Console.WriteLine($"Forward: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("There is no next page");
                        }
                        break;

                    case 4:
                        Console.WriteLine($"Current page: {currentPage}");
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
