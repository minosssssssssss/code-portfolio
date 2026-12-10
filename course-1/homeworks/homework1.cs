//1 zad
//int[] grades = { 5, 4, 3, 5, 2, 3, 5 }
//;
//int sum = 0;
//int fives = 0;
//int twos = 0;
//foreach (int grade in grades)
//{
//    sum += grade;
//    if (grade == 5) fives++;
//    if (grade == 2) twos++;
//}
//double average = sum / grades.Length;
//Console.WriteLine($"Средний балл: {average}");
//Console.WriteLine($"Количество пятёрок: {fives}");
//Console.WriteLine($"Количество двоек: {twos}");
//2 zad
//int[] number = { 1, 2 , 3, 4, 5}
//;
//Console.WriteLine("Прямой порядок:");
//for (int i = 0; i < number.Length; i++)
//{
//    Console.WriteLine(number[i]);
//}
//Console.WriteLine("Обратный порядок:");
//for (int i = number.Length - 1; i >= 0; i--)
//{
//    Console.WriteLine(number[i]);
//}
//3 zad
//for (int i = 1; i <= 20; i++)
//{
//    if (i % 2 != 0)
//        continue;
//    Console.WriteLine(i);
//}
//4 zad
//string password = "1234";
//int maxattempts = 3;
//bool access = false;
//for (int attempt = 1; attempt <= maxattempts; attempt++)
//{
//    Console.WriteLine($"Введите пароль. Попытка номер {attempt} ");
//    string passattempt = Console.ReadLine();
//    if (passattempt == password)
//    {
//        Console.WriteLine("Доступ разрешен");
//        access = true;
//        break;
//    }
//    else
//    {
//        Console.WriteLine("Доступ запрещён");
//    }
//}
//if (access == false)
//{
//    Console.WriteLine("Доступ запрещён");
//}