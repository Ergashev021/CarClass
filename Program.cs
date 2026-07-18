using CarClass.ClassOfCar;


Console.WriteLine("========OOP ga oid Amaliyot=========");
var GM = new Car
{
    Brand = "Chevrolet",
    Model = "Gentra",
    Year = 2024,
    FuelLevel = 65
};
GM.ShowInfo();
GM.Drive(10);
GM.ReFuel(25);

Console.WriteLine("========2--Amaliyot ========");
var Toyota = new Car
{
    Brand = "Toyota",
    Model = "Camry",
    Year = 2025,
    FuelLevel = 63
};
Toyota.ShowInfo();
Toyota.Drive(50);
Toyota.ReFuel(45);


