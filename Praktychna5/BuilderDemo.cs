using System;

class Computer
{
    public string Processor;
    public string Ram;
    public string Storage;
    public string VideoCard;

    public void Show()
    {
        Console.WriteLine("Процесор: " + Processor);
        Console.WriteLine("Оперативна пам'ять: " + Ram);
        Console.WriteLine("Накопичувач: " + Storage);
        Console.WriteLine("Відеокарта: " + (VideoCard ?? "відсутня"));
    }
}

interface IComputerBuilder
{
    void Reset();
    void SetProcessor();
    void SetRam();
    void SetStorage();
    void SetVideoCard();
    Computer GetResult();
}

class GamingComputerBuilder : IComputerBuilder
{
    private Computer computer = new Computer();

    public void Reset()
    {
        computer = new Computer();
    }

    public void SetProcessor()
    {
        computer.Processor = "Intel Core i7";
    }

    public void SetRam()
    {
        computer.Ram = "32 GB DDR5";
    }

    public void SetStorage()
    {
        computer.Storage = "1 TB NVMe SSD";
    }

    public void SetVideoCard()
    {
        computer.VideoCard = "NVIDIA RTX 4070";
    }

    public Computer GetResult()
    {
        Computer result = computer;
        Reset();
        return result;
    }
}

class OfficeComputerBuilder : IComputerBuilder
{
    private Computer computer = new Computer();

    public void Reset()
    {
        computer = new Computer();
    }

    public void SetProcessor()
    {
        computer.Processor = "Intel Core i3";
    }

    public void SetRam()
    {
        computer.Ram = "8 GB DDR4";
    }

    public void SetStorage()
    {
        computer.Storage = "256 GB SSD";
    }

    public void SetVideoCard()
    {
        computer.VideoCard = "вбудована";
    }

    public Computer GetResult()
    {
        Computer result = computer;
        Reset();
        return result;
    }
}

class ComputerDirector
{
    public void BuildFullComputer(IComputerBuilder builder)
    {
        builder.Reset();
        builder.SetProcessor();
        builder.SetRam();
        builder.SetStorage();
        builder.SetVideoCard();
    }

    public void BuildMinimalComputer(IComputerBuilder builder)
    {
        builder.Reset();
        builder.SetProcessor();
        builder.SetRam();
        builder.SetStorage();
    }
}

static class BuilderDemo
{
    public static void Run()
    {
        ComputerDirector director = new ComputerDirector();

        IComputerBuilder gamingBuilder = new GamingComputerBuilder();
        IComputerBuilder officeBuilder = new OfficeComputerBuilder();

        Console.WriteLine();
        Console.WriteLine("Ігровий комп'ютер (повна збірка):");
        director.BuildFullComputer(gamingBuilder);
        gamingBuilder.GetResult().Show();

        Console.WriteLine();
        Console.WriteLine("Офісний комп'ютер (повна збірка):");
        director.BuildFullComputer(officeBuilder);
        officeBuilder.GetResult().Show();

        Console.WriteLine();
        Console.WriteLine("Ігровий комп'ютер (мінімальна збірка, без відеокарти):");
        director.BuildMinimalComputer(gamingBuilder);
        gamingBuilder.GetResult().Show();
    }
}