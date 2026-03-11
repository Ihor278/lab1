using System;
using System.Collections.Generic;
using System.Text;

class Baggage
{
    public string Id { get; set; }
    public double Weight { get; set; }

    public Baggage(string id, double weight)
    {
        Id = id;
        Weight = weight;
    }

    public override string ToString()
    {
        return $"Багаж №{Id}, вага: {Weight} кг";
    }
}

class Passenger
{
    public string Name { get; set; }

    private BaggageDepartment department;

    public Passenger(string name, BaggageDepartment dep)
    {
        Name = name;
        department = dep;
    }

    public void AddBaggage(Baggage baggage)
    {
        department.RegisterBaggage(this, baggage);
    }

    public void ShowBaggage()
    {
        department.ShowPassengerBaggage(this);
    }
}

class BaggageDepartment
{
    private Dictionary<Passenger, List<Baggage>> storage =
        new Dictionary<Passenger, List<Baggage>>();

    public void RegisterBaggage(Passenger passenger, Baggage baggage)
    {
        if (!storage.ContainsKey(passenger))
            storage[passenger] = new List<Baggage>();

        storage[passenger].Add(baggage);
    }

    public void ShowPassengerBaggage(Passenger passenger)
    {
        Console.WriteLine($"Пасажир: {passenger.Name}");

        if (storage.ContainsKey(passenger))
        {
            foreach (var bag in storage[passenger])
                Console.WriteLine("  " + bag);
        }
        else
        {
            Console.WriteLine("  Багаж відсутній");
        }
    }

    public void ShowAllBaggage()
    {
        foreach (var entry in storage)
        {
            Console.WriteLine($"\nПасажир: {entry.Key.Name}");

            foreach (var bag in entry.Value)
                Console.WriteLine("  " + bag);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        BaggageDepartment department = new BaggageDepartment();
        List<Passenger> passengers = new List<Passenger>();

        while (true)
        {
            Console.WriteLine("\n===== СИСТЕМА ОБЛІКУ БАГАЖУ =====");
            Console.WriteLine("1. Додати пасажира");
            Console.WriteLine("2. Додати багаж пасажиру");
            Console.WriteLine("3. Показати багаж пасажира");
            Console.WriteLine("4. Показати весь багаж");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введіть ім'я пасажира: ");
                    string name = Console.ReadLine();

                    Passenger p = new Passenger(name, department);
                    passengers.Add(p);

                    Console.WriteLine("Пасажира додано.");
                    break;

                case "2":
                    if (passengers.Count == 0)
                    {
                        Console.WriteLine("Спочатку додайте пасажирів.");
                        break;
                    }

                    for (int i = 0; i < passengers.Count; i++)
                        Console.WriteLine($"{i + 1}. {passengers[i].Name}");

                    Console.Write("Оберіть пасажира: ");
                    int index = int.Parse(Console.ReadLine()) - 1;

                    Console.Write("Введіть номер багажу: ");
                    string id = Console.ReadLine();

                    Console.Write("Введіть вагу багажу: ");
                    double weight = double.Parse(Console.ReadLine());

                    passengers[index].AddBaggage(new Baggage(id, weight));

                    Console.WriteLine("Багаж додано.");
                    break;

                case "3":
                    if (passengers.Count == 0)
                    {
                        Console.WriteLine("Немає пасажирів.");
                        break;
                    }

                    for (int i = 0; i < passengers.Count; i++)
                        Console.WriteLine($"{i + 1}. {passengers[i].Name}");

                    Console.Write("Оберіть пасажира: ");
                    int pIndex = int.Parse(Console.ReadLine()) - 1;

                    passengers[pIndex].ShowBaggage();
                    break;

                case "4":
                    department.ShowAllBaggage();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }
}