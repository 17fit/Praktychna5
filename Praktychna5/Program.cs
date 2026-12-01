using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Будівельник (Builder) - породжувальний");
            Console.WriteLine("2. Фасад (Facade) - структурний");
            Console.WriteLine("3. Команда (Command) - поведінковий");
            Console.WriteLine("0. Вихід");

            int choice = Input.ReadInt("Оберіть патерн: ", 0, 3);

            if (choice == 1)
            {
                BuilderDemo.Run();
            }
            else if (choice == 2)
            {
                FacadeDemo.Run();
            }
            else if (choice == 3)
            {
                CommandDemo.Run();
            }
            else
            {
                return;
            }
        }
    }
}

static class Input
{
    public static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            string line = Console.ReadLine();

            if (int.TryParse(line, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Введіть число від " + min + " до " + max);
        }
    }

    public static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string line = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(line))
            {
                return line.Trim();
            }

            Console.WriteLine("Текст не може бути порожнім");
        }
    }
}