namespace CarClass.ClassOfCar;
public class Car
{
    public string Brand;
    public string Model;
    public int Year;
    public double FuelLevel;
    public void ShowInfo()
    {
        Console.WriteLine($" Brand Of Car: {Brand} \n Model Of Car: {Model} \n ManufactureYear: {Year} \n Rate Of Fuel: {FuelLevel}");

    }
    public void Drive(double km)
    {
        double usedFuel = km / 10;
        if(usedFuel > FuelLevel)
        {
            Console.WriteLine("Not enuogh fuel");
        }
        else
        {
            FuelLevel -= usedFuel;
            Console.WriteLine($" Car is {km} moved");
            Console.WriteLine($" Rate of fuel {FuelLevel}");
        }
    }
    public void ReFuel(double amount)
    {
        if(FuelLevel + amount > 100)
        {
            FuelLevel = 100;
        }
        else
        {
            FuelLevel += amount;
        }
        Console.WriteLine($"Balance of Fuel {FuelLevel}");
    }
    
}

