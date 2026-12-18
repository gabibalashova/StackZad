namespace ReverseTheWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();
            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < word.Length; i++)
            {
                stack.Push(word[i]);
            }
            Console.Write("Word in reverse: ");
            while (stack.Count > 0)
            {
                Console.Write(stack.Pop());
            }
        }
    }
}
