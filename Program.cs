namespace LectureActivity1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello world!");
        string name;
        do
        {
            Console.WriteLine("What is your name?");
            name = Console.ReadLine();
        }
        while (name.Length == 0);
        Console.WriteLine("Nice to meet you, " + name + ".");
    }
}