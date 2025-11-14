using System;

// Менеджер завдань 

interface ITask
{
    void Start();
    void Complete();
    string GetTaskInfo();
}

class WorkTask : ITask
{
    public string Title { get; set; }
    public bool IsDone { get; set; }
    public int Priority { get; set; }

    public WorkTask(string title, int priority)
    {
        Title = title;
        Priority = priority;
    }

    public void Start()
    {
        Console.WriteLine($"{Title} (Work) started");
    }

    public void Complete()
    {
        IsDone = true;
        Console.WriteLine($"{Title} completed");
    }

    public string GetTaskInfo()
    {
        return $"{Title}, priority {Priority}, completed = {IsDone}";
    }
}

class PersonalTask : ITask
{
    public string Description { get; set; }
    public bool Done { get; set; }

    public PersonalTask(string desc)
    {
        Description = desc;
    }

    public void Start()
    {
        Console.WriteLine($"Personal task \"{Description}\" started");
    }

    public void Complete()
    {
        Done = true;
    }

    public string GetTaskInfo()
    {
        return $"{Description}, done = {Done}";
    }
}

class StudyTask : ITask
{
    public string Subject { get; set; }
    public bool Finished { get; set; }

    public StudyTask(string subject)
    {
        Subject = subject;
    }

    public void Start()
    {
        Console.WriteLine($"Studying {Subject} started");
    }

    public void Complete()
    {
        Finished = true;
    }

    public string GetTaskInfo()
    {
        return $"Study: {Subject}, finished = {Finished}";
    }
}



// Музичний програвач 


interface IPlayable
{
    void Play();
    void Pause();
    void Stop();
}

interface IRecordable
{
    void Record();
}

class MusicTrack : IPlayable, IRecordable
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public double Duration { get; set; }

    public MusicTrack(string title, string artist, double duration)
    {
        Title = title;
        Artist = artist;
        Duration = duration;
    }

    public void Play()
    {
        Console.WriteLine($"{Title} is playing");
    }

    public void Pause()
    {
        Console.WriteLine($"{Title} paused");
    }

    public void Stop()
    {
        Console.WriteLine($"{Title} stopped");
    }

    public void Record()
    {
        Console.WriteLine($"{Title} recording started");
    }
}

//Електронний пристрій магазину 

interface IProduct
{
    void DisplayInfo();
}

interface IShoppable
{
    void AddToCart();
}

class ElectronicDevice : IProduct, IShoppable
{
    public string Name { get; set; }
    public string Maker { get; set; }
    public double Price { get; set; }

    public ElectronicDevice(string name, string maker, double price)
    {
        Name = name;
        Maker = maker;
        Price = price;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Name}, {Maker}, {Price} USD");
    }

    public void AddToCart()
    {
        Console.WriteLine($"{Name} added to cart");
    }
}

class Smartphone : ElectronicDevice
{
    public int CameraMP { get; set; }

    public Smartphone(string name, string maker, double price, int cameraMP)
        : base(name, maker, price)
    {
        CameraMP = cameraMP;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Camera: {CameraMP}MP");
    }
}

class Laptop : ElectronicDevice
{
    public int RAM { get; set; }

    public Laptop(string name, string maker, double price, int ram)
        : base(name, maker, price)
    {
        RAM = ram;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"RAM: {RAM} GB");
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Task Manager ===");

        ITask t1 = new WorkTask("Prepare budget report", 2);
        ITask t2 = new PersonalTask("Buy groceries");
        ITask t3 = new StudyTask("Physics");

        t1.Start();
        t1.Complete();
        Console.WriteLine(t1.GetTaskInfo());

        t2.Start();
        t2.Complete();
        Console.WriteLine(t2.GetTaskInfo());

        t3.Start();
        Console.WriteLine(t3.GetTaskInfo());

        Console.WriteLine("\n=== Music Player ===");

        MusicTrack m1 = new MusicTrack("SOLO", "Jennie (BLACKPINK)", 2.50);

        m1.Play();
        m1.Pause();
        m1.Record();
        m1.Stop();

        Console.WriteLine("\n=== Electronic Devices ===");

        Smartphone phone = new Smartphone("Astra X5", "NovaTech", 799, 64);
        Laptop laptop = new Laptop("ProBook Z17", "ByteCore", 1299, 32);

        phone.DisplayInfo();
        phone.AddToCart();

        laptop.DisplayInfo();
        laptop.AddToCart();
    }
}
