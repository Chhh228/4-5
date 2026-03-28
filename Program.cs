using System;

// ==========================================
// ЗАДАНИЕ №1: Класс «Книга»
// ==========================================
public class Book
{
    public string Title;
    public string Author;
    public int Year;

    public void GetInfo()
    {
        Console.WriteLine($"«{Title}» - {Author} ({Year})");
    }
}

// ==========================================
// ЗАДАНИЕ №2: Наследование «Смартфон»
// ==========================================
public class Device
{
    public string Brand;

    public void TurnOn()
    {
        Console.WriteLine($"Устройство {Brand} включено!");
    }
}

public class Smartphone : Device
{
    public string OS;

    public void InstallApp(string appName)
    {
        Console.WriteLine($"Приложение '{appName}' установлено на {Brand} с {OS}");
    }
}

// ==========================================
// ОСНОВНАЯ ПРОГРАММА (объединяет все задания)
// ==========================================
class Program
{
    static void Main()
    {
        Console.WriteLine("=== ОБЪЕДИНЁННАЯ ЛАБОРАТОРНАЯ ===");
        Console.WriteLine("1 - Задание №1 (Класс Book)");
        Console.WriteLine("2 - Задание №2 (Наследование Smartphone)");
        Console.WriteLine("3 - Задание №3 (Обработка исключений)");
        Console.WriteLine("4 - Все задания подряд");
        Console.Write("\nВыберите номер (1-4): ");
        
        string choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                Task1_Book();
                break;
            case "2":
                Task2_Smartphone();
                break;
            case "3":
                Task3_Exception();
                break;
            case "4":
                Task1_Book();
                Console.WriteLine("\n" + new string('-', 40) + "\n");
                Task2_Smartphone();
                Console.WriteLine("\n" + new string('-', 40) + "\n");
                Task3_Exception();
                break;
            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    // Метод для Задания №1
    static void Task1_Book()
    {
        Console.WriteLine(">>> ЗАДАНИЕ №1: Класс Book <<<\n");
        
        Book book1 = new Book();
        book1.Title = "Война и мир";
        book1.Author = "Лев Толстой";
        book1.Year = 1869;

        Book book2 = new Book
        {
            Title = "1984",
            Author = "Джордж Оруэлл",
            Year = 1949
        };

        Console.WriteLine("Книга 1:");
        book1.GetInfo();

        Console.WriteLine("\nКнига 2:");
        book2.GetInfo();
    }

    // Метод для Задания №2
    static void Task2_Smartphone()
    {
        Console.WriteLine(">>> ЗАДАНИЕ №2: Наследование <<<\n");
        
        Smartphone phone = new Smartphone();
        
        phone.Brand = "iPhone";
        phone.OS = "iOS 17";

        phone.TurnOn();
        phone.InstallApp("Telegram");
        
        Console.WriteLine($"\nБренд: {phone.Brand}, ОС: {phone.OS}");
    }

    // Метод для Задания №3
    static void Task3_Exception()
    {
        Console.WriteLine(">>> ЗАДАНИЕ №3: Обработка исключений <<<\n");
        
        int[] numbers = { 10, 20, 30 };

        Console.WriteLine("Массив создан: [10, 20, 30]");
        Console.Write("Введите индекс элемента (от 0 до 2): ");

        try
        {
            string input = Console.ReadLine();
            int index = int.Parse(input);

            Console.WriteLine($"Значение по индексу {index}: {numbers[index]}");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Ошибка: индекс вне границ массива");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: нужно вводить только целые числа!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
        }

        Console.WriteLine("\nПрограмма завершена");
    }
}