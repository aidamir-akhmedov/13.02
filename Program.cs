using System;
using System.Collections.Generic;

public class Book
{
    public string Title;
    public string Author;
    public int Year;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}


public class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int StudentId { get; set; }
    public double AverageGrade { get; private set; }

    public Student(string firstName, string lastName, int studentId)
    {
        FirstName = firstName;
        LastName = lastName;
        StudentId = studentId;
        AverageGrade = 0.0;
    }

    public void UpdateGrade(double newGrade)
    {
        AverageGrade = newGrade;
    }
}

public enum TrafficLightColor
{
    Red,
    Yellow,
    Green
}

public class TrafficLight
{
    public TrafficLightColor CurrentColor { get; private set; }

    public TrafficLight(TrafficLightColor startColor)
    {
        CurrentColor = startColor;
    }

    public void ChangeColor()
    {
        if (CurrentColor == TrafficLightColor.Red)
            CurrentColor = TrafficLightColor.Green;
        else if (CurrentColor == TrafficLightColor.Green)
            CurrentColor = TrafficLightColor.Yellow;
        else if (CurrentColor == TrafficLightColor.Yellow)
            CurrentColor = TrafficLightColor.Red;
    }
}

public class Rectangle
{
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height)
    {
        if (width > 0 && height > 0)
        {
            Width = width;
            Height = height;
        }
    }

    public double Area => Width * Height;
    public double Perimeter => 2 * (Width + Height);
}

public class BankAccount
{
    public string AccountNumber { get; }
    public string OwnerName { get; set; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber, string ownerName)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
            Balance -= amount;
    }
}

public class LibraryBook
{
    private string title;
    private string author;
    private int year;

    public string Title
    {
        get { return title; }
        set { title = value; }
    }

    public string Author
    {
        get { return author; }
        set { author = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

    public bool IsAvailable { get; set; }

    public LibraryBook(string title, string author, int year)
    {
        this.title = title;
        this.author = author;
        this.year = year;
        IsAvailable = true;
    }
}

public class Library
{
    private List<LibraryBook> books = new List<LibraryBook>();

    public void AddBook(LibraryBook book)
    {
        books.Add(book);
    }

    public List<LibraryBook> FindBooksByAuthor(string author)
    {
        List<LibraryBook> result = new List<LibraryBook>();
        foreach (var book in books)
        {
            if (book.Author == author)
                result.Add(book);
        }
        return result;
    }

    public void BorrowBook(string title)
    {
        foreach (var book in books)
        {
            if (book.Title == title && book.IsAvailable)
            {
                book.IsAvailable = false;
                Console.WriteLine($"Книга '{title}' взята");
                return;
            }
        }
        Console.WriteLine($"Книга '{title}' недоступна");
    }
}

public class GameCharacter
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Strength { get; set; }

    public GameCharacter(string name, int health, int strength)
    {
        Name = name;
        Health = health;
        Strength = strength;
    }

    public void Attack(GameCharacter enemy)
    {
        enemy.Health -= Strength;
        Console.WriteLine($"{Name} атакует {enemy.Name} на {Strength} урона");
    }

    public void Attack(GameCharacter enemy, int multiplier)
    {
        int damage = Strength * multiplier;
        enemy.Health -= damage;
        Console.WriteLine($"{Name} атакует {enemy.Name} на {damage} урона (усиленно)");
    }

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"{Name} лечится на {amount}");
    }
}

public enum DeviceStatus
{
    Off,
    On,
    Standby
}

public class SmartDevice
{
    public string Name { get; set; }
    public DeviceStatus Status { get; set; }
    public int PowerConsumption { get; set; }

    public SmartDevice(string name, int powerConsumption)
    {
        Name = name;
        PowerConsumption = powerConsumption;
        Status = DeviceStatus.Off;
    }
}

public class SmartRoom
{
    public List<SmartDevice> Devices { get; } = new List<SmartDevice>();

    public int TotalPowerConsumption
    {
        get
        {
            int total = 0;
            foreach (var device in Devices)
            {
                if (device.Status == DeviceStatus.On)
                    total += device.PowerConsumption;
            }
            return total;
        }
    }

    public void AddDevice(SmartDevice device)
    {
        Devices.Add(device);
    }

    public void TurnOnAllDevices()
    {
        foreach (var device in Devices)
            device.Status = DeviceStatus.On;
    }

    public void TurnOffAllDevices()
    {
        foreach (var device in Devices)
            device.Status = DeviceStatus.Off;
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

public class OrderItem
{
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => Product.Price * Quantity;

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }
}

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public List<OrderItem> Items { get; } = new List<OrderItem>();

    public decimal OrderTotal
    {
        get
        {
            decimal total = 0;
            foreach (var item in Items)
                total += item.TotalPrice;
            return total;
        }
    }

    public Order(int orderId, string customerName)
    {
        OrderId = orderId;
        CustomerName = customerName;
    }

    public void AddItem(Product product, int quantity)
    {
        Items.Add(new OrderItem(product, quantity));
    }
}


public enum Direction { None, Up, Down }
public enum DoorStatus { Open, Closed }

public class Elevator
{
    private int currentFloor;
    private Direction direction;
    private DoorStatus doorStatus;
    private bool isMoving;

    public int MaxFloor { get; }
    public int MinFloor => 1;

    public Elevator(int maxFloor)
    {
        MaxFloor = maxFloor;
        currentFloor = 1;
        direction = Direction.None;
        doorStatus = DoorStatus.Closed;
        isMoving = false;
    }

    public void Call(int targetFloor)
    {
        if (targetFloor < MinFloor || targetFloor > MaxFloor)
        {
            Console.WriteLine("Неверный этаж");
            return;
        }

        if (targetFloor > currentFloor)
            direction = Direction.Up;
        else if (targetFloor < currentFloor)
            direction = Direction.Down;
        else
            direction = Direction.None;

        isMoving = true;
        doorStatus = DoorStatus.Closed;
        Console.WriteLine($"Лифт вызван на {targetFloor} этаж");

        currentFloor = targetFloor;
        isMoving = false;
        direction = Direction.None;
    }

    public void MoveTo(int targetFloor)
    {
        if (targetFloor < MinFloor || targetFloor > MaxFloor)
        {
            Console.WriteLine("Неверный этаж");
            return;
        }

        if (doorStatus == DoorStatus.Open)
        {
            Console.WriteLine("Закройте двери");
            return;
        }

        if (targetFloor > currentFloor)
            direction = Direction.Up;
        else if (targetFloor < currentFloor)
            direction = Direction.Down;
        else
            direction = Direction.None;

        isMoving = true;
        Console.WriteLine($"Едем на {targetFloor} этаж");

        currentFloor = targetFloor;
        isMoving = false;
        direction = Direction.None;
    }

    public void OpenDoor()
    {
        if (!isMoving)
        {
            doorStatus = DoorStatus.Open;
            Console.WriteLine("Двери открыты");
        }
    }

    public void CloseDoor()
    {
        doorStatus = DoorStatus.Closed;
        Console.WriteLine("Двери закрыты");
    }

    public string Status
    {
        get
        {
            if (isMoving)
                return $"Moving {direction} to floor {currentFloor}";
            else
                return $"Stopped on floor {currentFloor}, doors {doorStatus.ToString().ToLower()}";
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1");
        Book book1 = new Book("Война и мир", "Толстой", 1869);
        Book book2 = new Book("Преступление и наказание", "Достоевский", 1866);
        Console.WriteLine($"{book1.Title}, {book1.Author}, {book1.Year}");
        Console.WriteLine($"{book2.Title}, {book2.Author}, {book2.Year}");

        Console.WriteLine("\nЗадача 2");
        Student student = new Student("Иван", "Петров", 12345);
        Console.WriteLine($"{student.FirstName} {student.LastName}, ID: {student.StudentId}, Средний балл: {student.AverageGrade}");
        student.UpdateGrade(4.5);
        Console.WriteLine($"После обновления: {student.AverageGrade}");

        Console.WriteLine("\nЗадача 3");
        TrafficLight light = new TrafficLight(TrafficLightColor.Red);
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Цвет: {light.CurrentColor}");
            light.ChangeColor();
        }

        Console.WriteLine("\nЗадача 4");
        Rectangle rect1 = new Rectangle(5, 3);
        Rectangle rect2 = new Rectangle(4, 4);
        Console.WriteLine($"5x3: Площадь={rect1.Area}, Периметр={rect1.Perimeter}");
        Console.WriteLine($"4x4: Площадь={rect2.Area}, Периметр={rect2.Perimeter}");

        Console.WriteLine("\nЗадача 5");
        BankAccount account = new BankAccount("123456", "Петр Сидоров");
        account.Deposit(1000);
        account.Withdraw(300);
        Console.WriteLine($"Баланс: {account.Balance}");

        Console.WriteLine("\nЗадача 6");
        Library library = new Library();
        library.AddBook(new LibraryBook("1984", "Оруэлл", 1949));
        library.AddBook(new LibraryBook("Скотный двор", "Оруэлл", 1945));
        library.AddBook(new LibraryBook("Мастер и Маргарита", "Булгаков", 1967));

        var orwellBooks = library.FindBooksByAuthor("Оруэлл");
        Console.WriteLine("Книги Оруэлла:");
        foreach (var book in orwellBooks)
            Console.WriteLine($"- {book.Title}");

        library.BorrowBook("1984");
        library.BorrowBook("1984");

        Console.WriteLine("\nЗадача 7");
        GameCharacter warrior = new GameCharacter("Воин", 100, 15);
        GameCharacter mage = new GameCharacter("Маг", 80, 10);

        warrior.Attack(mage);
        mage.Attack(warrior, 2);
        mage.Heal(20);
        Console.WriteLine($"Воин: {warrior.Health} HP, Маг: {mage.Health} HP");

        Console.WriteLine("\nЗадача 8: Умный дом");
        SmartRoom room = new SmartRoom();
        room.AddDevice(new SmartDevice("Лампа", 60));
        room.AddDevice(new SmartDevice("Кондиционер", 2000));
        room.AddDevice(new SmartDevice("Телевизор", 150));

        room.TurnOnAllDevices();
        Console.WriteLine($"Общее потребление: {room.TotalPowerConsumption} Вт");

        Console.WriteLine("\nЗадача 9");
        Product p1 = new Product(1, "Ноутбук", 50000);
        Product p2 = new Product(2, "Мышь", 1500);

        Order order = new Order(1001, "Анна");
        order.AddItem(p1, 1);
        order.AddItem(p2, 2);

        Console.WriteLine($"Заказ #{order.OrderId}, Клиент: {order.CustomerName}");
        foreach (var item in order.Items)
            Console.WriteLine($"- {item.Product.Name} x{item.Quantity} = {item.TotalPrice}");
        Console.WriteLine($"Итого: {order.OrderTotal}");

        Console.WriteLine("\nЗадача 10: Симулятор лифта");
        Elevator elevator = new Elevator(5);
        Console.WriteLine(elevator.Status);

        elevator.Call(4);
        Console.WriteLine(elevator.Status);

        elevator.OpenDoor();
        elevator.CloseDoor();

        elevator.MoveTo(2);
        Console.WriteLine(elevator.Status);
    }
}