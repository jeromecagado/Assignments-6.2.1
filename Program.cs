namespace Assignments_6._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackArray stack = new StackArray(5);
            stack.Push("Sadio Mane");
            stack.Push("Mo Salah");
            stack.Push("Steven Gerrard");
            stack.Push("Flo Writz");
            stack.Push("Virgil");
            stack.Display();
            Console.WriteLine($"Pop operation returns: {stack.Pop()}");
            stack.Display();
            Console.WriteLine($"Peek operation returns: {stack.Peek()}");

        }
    }
}
