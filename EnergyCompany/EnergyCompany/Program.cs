using System;
using EnergyCompany.Collections;
using EnergyCompany.Helpers;
using EnergyCompany.Models;


namespace EnergyCompany
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var meters = new MyList<ElectricMeter>();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine(" МЕНЮ");
                Console.WriteLine("1.  Добавить счётчик");
                Console.WriteLine("2.  Вставить счётчик на позицию");
                Console.WriteLine("3.  Удалить счётчик по индексу");
                Console.WriteLine("4.  Удалить последний счётчик");
                Console.WriteLine("5.  Удалить диапазон счётчиков");
                Console.WriteLine("6.  Очистить список");
                Console.WriteLine("7.  Получить счётчик по индексу");
                Console.WriteLine("8.  Вывести все счётчики");
                Console.WriteLine("9.  Найти счётчик (по владельцу)");
                Console.WriteLine("10. Сортировать (по показаниям)");
                Console.WriteLine("11. Перевернуть список");
                Console.WriteLine("12. Удалить дубликаты");
                Console.WriteLine("13. Добавить диапазон (1000 счётчиков)");
                Console.WriteLine("14. Проверка foreach");
                Console.WriteLine("0.  Выход");
                Console.WriteLine($"\nВсего счётчиков: {meters.Count}");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddMeter(meters);
                            break;
                        case "2":
                            InsertMeter(meters);
                            break;
                        case "3":
                            RemoveAtMeter(meters);
                            break;
                        case "4":
                            RemoveLastMeter(meters);
                            break;
                        case "5":
                            RemoveRangeMeter(meters);
                            break;
                        case "6":
                            meters.Clear();
                            Console.WriteLine(" Список очищен");
                            break;
                        case "7":
                            GetMeter(meters);
                            break;
                        case "8":
                            Console.WriteLine("\n ВСЕ СЧЁТЧИКИ");
                            meters.Print();
                            break;
                        case "9":
                            FindMeter(meters);
                            break;
                        case "10":
                            SortMeters(meters);
                            break;
                        case "11":
                            meters.Reverse();
                            Console.WriteLine(" Список перевёрнут");
                            break;
                        case "12":
                            meters.Distinct();
                            Console.WriteLine(" Дубликаты удалены");
                            break;
                        case "13":
                            AddRangeMeters(meters);
                            break;
                        case "14":
                            TestForeach(meters);
                            break;
                        case "0":
                            exit = true;
                            Console.WriteLine("Выход из программы...");
                            break;
                        default:
                            Console.WriteLine(" Неверный выбор");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Ошибка: {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static void AddMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите номер счётчика: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Введите адрес: ");
            string address = Console.ReadLine();

            Console.Write("Введите показания (кВт·ч): ");
            double readings = double.Parse(Console.ReadLine());

            Console.Write("Введите дату поверки (дд.мм.гггг): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            Console.Write("Введите владельца: ");
            string owner = Console.ReadLine();

            meters.Add(new ElectricMeter(number, address, readings, date, owner));
            Console.WriteLine(" Счётчик добавлен");
        }

        static void InsertMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите позицию: ");
            int index = int.Parse(Console.ReadLine());

            Console.Write("Введите номер счётчика: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Введите адрес: ");
            string address = Console.ReadLine();

            meters.Insert(index, new ElectricMeter(number, address, 0, DateTime.Now, "Новый владелец"));
            Console.WriteLine(" Счётчик вставлен");
        }

        static void RemoveAtMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите индекс для удаления: ");
            int index = int.Parse(Console.ReadLine());
            meters.RemoveAt(index);
            Console.WriteLine(" Счётчик удалён");
        }

        static void RemoveLastMeter(MyList<ElectricMeter> meters)
        {
            meters.RemoveLast();
            Console.WriteLine(" Последний счётчик удалён");
        }

        static void RemoveRangeMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите начальный индекс: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Введите конечный индекс: ");
            int end = int.Parse(Console.ReadLine());
            meters.RemoveRange(start, end);
            Console.WriteLine(" Диапазон удалён");
        }

        static void GetMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите индекс: ");
            int index = int.Parse(Console.ReadLine());
            var meter = meters.Get(index);
            Console.WriteLine($"\n Найдено: {meter}");
        }

        static void FindMeter(MyList<ElectricMeter> meters)
        {
            Console.Write("Введите имя владельца для поиска: ");
            string ownerName = Console.ReadLine();

            var found = meters.Find(m => m.Owner.Contains(ownerName, StringComparison.OrdinalIgnoreCase));

            if (found != null)
                Console.WriteLine($"\n Найдено: {found}");
            else
                Console.WriteLine("\n Не найдено");
        }

        static void SortMeters(MyList<ElectricMeter> meters)
        {
            Console.WriteLine("1 - По возрастанию");
            Console.WriteLine("0 - По убыванию");
            Console.Write("Выберите порядок: ");
            int order = int.Parse(Console.ReadLine());

            meters.Sort(order);
            Console.WriteLine(" Сортировка выполнена");
        }

        static void AddRangeMeters(MyList<ElectricMeter> meters)
        {
            Console.WriteLine("Генерация 1000 счётчиков...");
            var tempList = new MyList<ElectricMeter>();

            for (int i = 0; i < 1000; i++)
            {
                tempList.Add(DataGenerator.GenerateMeter(meters.Count + i));
            }

            meters.AddRange(tempList);
            Console.WriteLine($"✓ Добавлено 1000 счётчиков. Всего: {meters.Count}");
        }

        static void TestForeach(MyList<ElectricMeter> meters)
        {
            Console.WriteLine("\nПРОВЕРКА FOREACH (первые 5)");
            int count = 0;
            foreach (var meter in meters)
            {
                Console.WriteLine(meter);
                count++;
                if (count >= 5) break;
            }

            if (count == 0)
                Console.WriteLine("Список пуст");
        }
    }
}