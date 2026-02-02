namespace MyFirstProject;
class Home_appliances
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int Power { get; set; }
    public double Price { get; set; }
    public double CalculateEnergy(double electricityRate, double dailyHours)
    {

        return electricityRate * 365 * dailyHours;

    }
    public bool IsEnergyEfficient()
    {
        int maxPower = 1000;
        return Power <= maxPower;
    }
    public void Sound()
    {
        Console.WriteLine($"Прибор: {Name}");
    }
    public string Service()
    {
        return "Обслуживание раз в год";
    }
    public virtual void Location()
    {
        Console.WriteLine("Техника находится в комнате");
    }
    public virtual void Function()
    {
        Console.WriteLine("Техника выполняет следующую функцию");
    }
}

class Fridge : Home_appliances
{
    public int Volume { get; set; }
    public bool HasFreezer { get; set; }
    public override void Location()
    {
        Console.WriteLine("На кухне");
    }
    public override void Function()
    {
        Console.WriteLine("Хранит еду в холоде");
    }
    public new void Sound()
    {
        Console.WriteLine("вжжжжжжжж");
    }
    public new string Service()
    {
        return "Разморозка и чистка раз в 6 месяцев";
    }
}
class Program
{
    static void Main(string[] args)
    {
        Fridge Holodilnik = new Fridge
        {
            Name = "Smeg",
            Volume = 270,
            HasFreezer = true,
            Power = 90,
            Price = 199259.99
        };
        Holodilnik.Location();
        Holodilnik.Function();
        Holodilnik.Sound();
        Console.WriteLine(Holodilnik.Service());
        Home_appliances appliance = Holodilnik;
        appliance.Sound();
        appliance.Location();
    }
}