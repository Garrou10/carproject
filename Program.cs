using System;

// 🏁 VG: Enum för motortyp
public enum EngineType
{
    Bensin,
    Diesel,
    Hybrid,
    El
}

public class Car
{
    // 🚗 G: Fält (fields)
    public string Brand;
    public string Color;
    public int MaxSpeed;

    // ⚡ VG: Ytterligare fält
    public int Horsepower;
    public EngineType MotorType;

    // 📋 G: Metod – visar info
    public void ShowInfo()
    {
        Console.WriteLine($"Märke: {Brand}");
        Console.WriteLine($"Färg: {Color}");
        Console.WriteLine($"Maxhastighet: {MaxSpeed} km/h");
        
        // VG-info
        Console.WriteLine($"Hästkrafter: {Horsepower} hk");
        Console.WriteLine($"Motortyp: {MotorType}");
        Console.WriteLine(new string('-', 30));
    }

    // 🛣️ G: Körmetod
    public void Drive()
    {
        Console.WriteLine("The car is driving...");
    }

    // 📢 VG: Tutmetod
    public void Honk()
    {
        Console.WriteLine("Beep beep!");
    }

    // ⛽ VG: Bränsleinfo
    public void Fuel()
    {
        string energySource = MotorType switch
        {
            EngineType.Bensin => "bensin",
            EngineType.Diesel => "diesel",
            EngineType.Hybrid => "bensin och el",
            EngineType.El => "el",
            _ => "okänt"
        };
        Console.WriteLine($"Denna bil har {MotorType}-motor och tankas med {energySource}.");
    }

    // 🏎️ VG: Jämför hastighet
    public void IsFasterThan(Car otherCar)
    {
        if (MaxSpeed > otherCar.MaxSpeed)
        {
            Console.WriteLine($"{Brand} är snabbare än {otherCar.Brand}!");
        }
        else if (MaxSpeed < otherCar.MaxSpeed)
        {
            Console.WriteLine($"{otherCar.Brand} är snabbare än {Brand}!");
        }
        else
        {
            Console.WriteLine($"{Brand} och {otherCar.Brand} har samma maxhastighet.");
        }
    }
}