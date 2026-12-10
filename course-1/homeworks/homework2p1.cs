var calculator = new Calculator();
while (true)
{
    Console.Write("Введите первое число (или exit): ");
    string input = Console.ReadLine();

    if (input == "exit")
    {
        Console.WriteLine("Программа завершена");
        break;
    }

    double a = double.Parse(input);

    Console.Write("Введите знак операции (+, -, *, /): ");
    string op = Console.ReadLine();

    Console.Write("Введите второе число: ");
    double b = double.Parse(Console.ReadLine());

    double result = 0;

    if (op == "+")
    {
        result = calculator.Add(a, b);
    }
    else if (op == "-")
    {
        result = calculator.Subtract(a, b);
    }
    else if (op == "*")
    {
        result = calculator.Multiply(a, b);
    }
    else if (op == "/")
    {
        result = calculator.Divide(a, b);
    }
    else
    {
        Console.WriteLine("Неизвестная операция");
        continue;
    }

    Console.WriteLine("Результат: " + result);
}


public class Calculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Subtract(double a, double b)
    {
        return a - b;
    }

    public double Multiply(double a, double b)
    {
        return a * b;
    }
    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Нельзя делить на ноль");
            return 0;
        }
        return a / b;
    }
}
