var kettle = new Kettle();
kettle.Name = "Redmond";
kettle.TurnOn();
kettle.Boil();
kettle.Beep();

var toaster = new Toaster();
toaster.Name = "Philips";
toaster.TurnOn();
toaster.Toast();
toaster.Beep();

public class Device
{
    public string Name { get; set; }
    public void TurnOn()
    {
        Console.WriteLine("Устройство включено");
    }
    public virtual void Beep()
    {
        Console.WriteLine("Устройство подаёт сигнал.");
    }
}
public class Toaster : Device
{
    public void Toast()
    {
        Console.WriteLine("Чайник кипятит воду.");
    }
    public override void Beep()
    {
        Console.WriteLine("Тостер пикнул: динь!");
    }
}
public class Kettle : Device
{
    public void Boil()
    {
        Console.WriteLine("Тостер поджаривает хлеб.");
    }
    public override void Beep()
    {
        Console.WriteLine("Чайник пикнул: пи-пи!");
    }
}