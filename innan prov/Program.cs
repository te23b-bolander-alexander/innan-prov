using System;
using System.Collections.Generic;


public class Car
{
    public int Passengers;
    public int Contraband;
    public bool AlreadyChecked = false;

    public bool Examine()
    {
        AlreadyChecked = true;
        
        if (Contraband == 0) return false;

        Random rnd = new Random();
        double catchChance = Contraband / 5.0;
        
        return rnd.NextDouble() < catchChance;
    }
}

public class CleanCar : Car
{
    public CleanCar()
    {
        Random rnd = new Random();
        Passengers = rnd.Next(1, 4);
        Contraband = 0;
    }
}

public class ContrabandCar : Car
{
    public ContrabandCar()
    {
        Random rnd = new Random();
        Passengers = rnd.Next(1, 5); 
        Contraband = rnd.Next(1, 5); 
    }
}

class Program
{
    static void Main()
    {
        List<Car> cars = new List<Car>();
        int amount = 0;

        
        while (amount <= 0)
        {
            Console.Write("Hur många bilar ska skapas? ");
            string input = Console.ReadLine();
            int.TryParse(input, out amount);
            
            if (amount <= 0) Console.WriteLine("Vänligen skriv ett tal högre än 0.");
        }

        
        Random rnd = new Random();
        for (int i = 0; i < amount; i++)
        {
            if (rnd.Next(2) == 0) cars.Add(new CleanCar());
            else cars.Add(new ContrabandCar());
        }

        Console.WriteLine($"{cars.Count} bilar har skapats och står vid gränsen!");

       
        while (true)
        {
            Console.WriteLine("\nVilken bil vill du undersöka? (0 till " + (cars.Count - 1) + ", eller 'q' för att avsluta)");
            string choice = Console.ReadLine();
            if (choice.ToLower() == "q") break;

            if (int.TryParse(choice, out int index) && index >= 0 && index < cars.Count)
            {
                Car target = cars[index];
                if (target.AlreadyChecked)
                {
                    Console.WriteLine("Den här bilen har du redan kollat!");
                }
                else if (target.Examine())
                {
                    Console.WriteLine($"BINGO! Du hittade {target.Contraband} stöldgods.");
                }
                else
                {
                    Console.WriteLine("Bilen ser ren ut (eller så missade du något...).");
                }
            }
        }
    }
}