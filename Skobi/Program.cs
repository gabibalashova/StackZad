namespace Skobi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a mathematical expression: ");
            string expression = Console.ReadLine();
            Stack<char> stack = new Stack<char>();
            bool correct = true;

            for (int i = 0; i < expression.Length; i++)
            {
                char symbol = expression[i];
                if (symbol == '(' || symbol == '[' || symbol == '{')
                {
                    stack.Push(symbol);
                }
                else if (symbol == ')' || symbol == ']' || symbol == '}')
                {
                    if (stack.Count == 0)
                    {
                        correct = false;
                        break;
                    }
                    char opening = stack.Pop();

                    if ((symbol == ')' && opening != '(') ||
                        (symbol == ']' && opening != '[') ||
                        (symbol == '}' && opening != '{'))
                    {
                        correct = false;
                        break;
                    }
                }
            }
            if (stack.Count != 0)
            {
                correct = false;
            }

            if (correct)
            {
                Console.WriteLine("The brackets are correctly opened and closed");
            }
            else
            {
                Console.WriteLine("The brackets are NOT correctly opened and closed");
            }
        }
    }
}
