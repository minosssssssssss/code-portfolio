var phone = new Phone();
phone.Model = "Samsung Galaxy";

phone.Charge(30);
Console.WriteLine("Заряд: " + phone.Battery + "%");

phone.Use(10);
Console.WriteLine("Заряд: " + phone.Battery + "%");

public class Phone
{
    public string Model { get; set; }
    int battery = 0;
    public int Battery = 0;
    public void Charge(int amount)
    {
        Battery = Battery + amount;
        if (Battery >100 )
        {
            Battery = 100;
        }
    }

    public void Use(int amount)
    {
        Battery = Battery - amount;
        if (Battery < 0)
        {
            Battery = 0;
        }    
    }
}