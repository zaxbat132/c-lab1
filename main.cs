
using System;

internal class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Tasks task = new Tasks();

        while (true)
        {
            Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Раздел 1");
            Console.WriteLine("2. Раздел 2");
            Console.WriteLine("3. Раздел 3");
            Console.WriteLine("4. Раздел 4");
            Console.WriteLine("0. Выход");

            int choice = ReadInt("Выберите раздел", 0, 4);

            if (choice == 0)
            {
                Console.WriteLine("Программа завершена.");
                break;
            }

            switch (choice)
            {
                case 1:
                    RunSection1(task);
                    break;
                case 2:
                    RunSection2(task);
                    break;
                case 3:
                    RunSection3(task);
                    break;
                case 4:
                    RunSection4(task);
                    break;
            }
        }
    }

    private static void RunSection1(Tasks task)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== РАЗДЕЛ 1 ===");
            Console.WriteLine("1. Дробная часть");
            Console.WriteLine("3. Букву в число");
            Console.WriteLine("5. Двузначное");
            Console.WriteLine("7. Диапазон");
            Console.WriteLine("9. Равенство");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задание", 0, 9);

            if (choice == 0)
                break;

            switch (choice)
            {
                case 1:
                    double number = ReadDouble();
                    Console.WriteLine("Результат: " + task.Fraction(number));
                    break;

                case 3:
                    char digit = ReadDigit();
                    Console.WriteLine("Результат: " + task.CharToNum(digit));
                    break;

                case 5:
                    int x = ReadInt("x", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.Is2Digits(x));
                    break;

                case 7:
                    int a = ReadInt("a", int.MinValue, int.MaxValue);
                    int b = ReadInt("b", int.MinValue, int.MaxValue);
                    int num = ReadInt("num", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.IsInRange(a, b, num));
                    break;

                case 9:
                    a = ReadInt("a", int.MinValue, int.MaxValue);
                    b = ReadInt("b", int.MinValue, int.MaxValue);
                    int c = ReadInt("c", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.IsEqual(a, b, c));
                    break;

                default:
                    Console.WriteLine("Такого задания нет.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void RunSection2(Tasks task)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== РАЗДЕЛ 2 ===");
            Console.WriteLine("1. Модуль числа");
            Console.WriteLine("3. Тридцать пять");
            Console.WriteLine("5. Тройной максимум");
            Console.WriteLine("7. Двойная сумма");
            Console.WriteLine("9. День недели");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задание", 0, 9);

            if (choice == 0)
                break;

            switch (choice)
            {
                case 1:
                    int x = ReadInt("x", -int.MaxValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.Abs(x));
                    break;

                case 3:
                    x = ReadInt("x", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.Is35(x));
                    break;

                case 5:
                    x = ReadInt("x", int.MinValue, int.MaxValue);
                    int y = ReadInt("y", int.MinValue, int.MaxValue);
                    int z = ReadInt("z", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.Max3(x, y, z));
                    break;

                case 7:
                    x = ReadInt("x", -1000000000, 1000000000);
                    y = ReadInt("y", -1000000000, 1000000000);
                    Console.WriteLine("Результат: " + task.Sum2(x, y));
                    break;

                case 9:
                    x = ReadInt("x", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.Day(x));
                    break;

                default:
                    Console.WriteLine("Такого задания нет.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void RunSection3(Tasks task)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== РАЗДЕЛ 3 ===");
            Console.WriteLine("1. Числа подряд");
            Console.WriteLine("3. Чётные числа");
            Console.WriteLine("5. Длина числа");
            Console.WriteLine("7. Квадрат");
            Console.WriteLine("9. Правый треугольник");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задание", 0, 9);

            if (choice == 0)
                break;

            switch (choice)
            {
                case 1:
                    int x = ReadInt("x", 0, 1000);
                    Console.WriteLine(task.ListNums(x));
                    break;

                case 3:
                    x = ReadInt("x", 0, 1000);
                    Console.WriteLine(task.Chet(x));
                    break;

                case 5:
                    long number = ReadLong();
                    Console.WriteLine("Результат: " + task.NumLen(number));
                    break;

                case 7:
                    x = ReadInt("x", 1, 100);
                    task.Square(x);
                    break;

                case 9:
                    x = ReadInt("x", 1, 100);
                    task.RightTriangle(x);
                    break;

                default:
                    Console.WriteLine("Такого задания нет.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void RunSection4(Tasks task)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== РАЗДЕЛ 4 ===");
            Console.WriteLine("1. Поиск первого значения");
            Console.WriteLine("3. Поиск максимального по модулю");
            Console.WriteLine("5. Добавление массива в массив");
            Console.WriteLine("7. Возвратный реверс");
            Console.WriteLine("9. Все вхождения");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Выберите задание", 0, 9);

            if (choice == 0)
                break;

            switch (choice)
            {
                case 1:
                    int[] arr = ReadArray("arr", 0);
                    int x = ReadInt("x", int.MinValue, int.MaxValue);
                    Console.WriteLine("Результат: " + task.FindFirst(arr, x));
                    break;

                case 3:
                    arr = ReadArray("arr", 1);
                    Console.WriteLine("Результат: " + task.MaxAbs(arr));
                    break;

                case 5:
                    arr = ReadArray("arr", 0);
                    int[] ins = ReadArray("ins", 0);
                    int pos = ReadInt("Позиция вставки", 0, arr.Length);
                    int[] result = task.Add(arr, ins, pos);
                    PrintArray(result);
                    break;

                case 7:
                    arr = ReadArray("arr", 0);
                    result = task.ReverseBack(arr);
                    Console.WriteLine("Новый массив:");
                    PrintArray(result);
                    Console.WriteLine("Исходный массив:");
                    PrintArray(arr);
                    break;

                case 9:
                    arr = ReadArray("arr", 0);
                    x = ReadInt("x", int.MinValue, int.MaxValue);
                    result = task.FindAll(arr, x);
                    PrintArray(result);
                    break;

                default:
                    Console.WriteLine("Такого задания нет.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static int ReadInt(string name, int min, int max)
    {
        while (true)
        {
            Console.Write(name + " (от " + min + " до " + max + "): ");
            int number;

            if (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Введите целое число.");
            }
            else if (number >= min && number <= max)
            {
                return number;
            }
            else
            {
                Console.WriteLine("Число вне допустимого диапазона.");
            }
        }
    }

    private static double ReadDouble()
    {
        while (true)
        {
            Console.Write("x (от -1000000000 до 1000000000): ");
            double number;

            if (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Введите число, используя дробный разделитель вашей системы.");
            }
            else if (number >= -1000000000 && number <= 1000000000)
            {
                return number;
            }
            else
            {
                Console.WriteLine("Число вне допустимого диапазона.");
            }
        }
    }

    private static char ReadDigit()
    {
        while (true)
        {
            Console.Write("Введите одну цифру от 0 до 9: ");
            char digit;

            if (!char.TryParse(Console.ReadLine(), out digit))
            {
                Console.WriteLine("Введите только один символ.");
            }
            else if (digit >= '0' && digit <= '9')
            {
                return digit;
            }
            else
            {
                Console.WriteLine("Нужна цифра от 0 до 9.");
            }
        }
    }

    private static long ReadLong()
    {
        while (true)
        {
            Console.Write("x (от " + long.MinValue + " до " + long.MaxValue + "): ");
            long number;

            if (long.TryParse(Console.ReadLine(), out number))
            {
                return number;
            }

            Console.WriteLine("Введите целое число из диапазона long.");
        }
    }

    private static int[] ReadArray(string name, int minLength)
    {
        int length = ReadInt("Размер " + name, minLength, 100);
        int[] arr = new int[length];

        for (int i = 0; i < length; i++)
        {
            arr[i] = ReadInt(name + "[" + i + "]", int.MinValue, int.MaxValue);
        }

        return arr;
    }

    private static void PrintArray(int[] arr)
    {
        Console.Write("[");

        for (int i = 0; i < arr.Length; i++)
        {
            if (i > 0)
                Console.Write(", ");

            Console.Write(arr[i]);
        }

        Console.WriteLine("]");
    }
}
