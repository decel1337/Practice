using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BidirectionalListTask
{
    // 1. Опис типу даних - компонент 1 
    public enum LicenseType
    {
        Trial,
        Standard,
        Enterprise,
        OpenSource
    }

    // 1. Опис типу даних для збереження в списку 
    public class SoftwareLicense
    {
        // Інкапсульовані поля
        private LicenseType _type;
        private decimal _cost; // Використовуємо decimal для грошей
        private bool _active;

        public LicenseType Type { get => _type; set => _type = value; }
        public decimal Cost { get => _cost; set => _cost = value; }
        public bool Active { get => _active; set => _active = value; }

        // Конструктор за замовчуванням
        public SoftwareLicense() { }

        public SoftwareLicense(LicenseType type, decimal cost, bool active)
        {
            Type = type;
            Cost = cost;
            Active = active;
        }

        public override string ToString()
        {
            return $"{Type,-12} | ${Cost,-8:F2} | {(Active ? "Так" : "Ні"),-5}";
        }
    }

    // 2. Опис типу вузлів списку
    public class Node
    {
        public SoftwareLicense Data { get; set; }
        public Node Next { get; set; }
        public Node Previous { get; set; }

        public Node(SoftwareLicense data)
        {
            Data = data;
        }
    }

    // 3. Опис абстрактного типу даних - Двозв'язний список
    public class LicenseList
    {
        // Посилання на перший та останній елементи
        private Node _head;
        private Node _tail;
        private int _count;

        // d) Властивість - довжина списку
        public int Count => _count;

        // a) Метод додавання елемента в середину списку
        public void InsertMiddle(SoftwareLicense data)
        {
            Node newNode = new Node(data);

            if (_head == null)
            {
                _head = _tail = newNode;
            }
            else
            {
                int midIndex = _count / 2;

                if (midIndex == 0) // Якщо був 1 елемент, вставляємо перед ним
                {
                    newNode.Next = _head;
                    _head.Previous = newNode;
                    _head = newNode;
                }
                else
                {
                    Node current = _head;
                    for (int i = 0; i < midIndex - 1; i++)
                    {
                        current = current.Next;
                    }

                    newNode.Next = current.Next;
                    newNode.Previous = current;

                    if (current.Next != null)
                        current.Next.Previous = newNode;

                    current.Next = newNode;

                    if (newNode.Next == null)
                        _tail = newNode;
                }
            }
            _count++;
        }

        // b) Метод видалення елемента з початку списку
        public void RemoveFirst()
        {
            if (_head == null)
                throw new InvalidOperationException("Помилка: Список порожній. Немає чого видаляти.");

            _head = _head.Next;
            if (_head != null)
                _head.Previous = null;
            else
                _tail = null; // Якщо список став порожнім

            _count--;
        }

        // c) Індексатор: читання та зміна за номером вузла
        public SoftwareLicense this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException($"Помилка: Індекс {index} поза межами списку.");

                Node current = GetNodeAt(index);
                return current.Data;
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException($"Помилка: Індекс {index} поза межами списку.");

                Node current = GetNodeAt(index);
                current.Data = value;
            }
        }

        private Node GetNodeAt(int index)
        {
            Node current = _head;
            for (int i = 0; i < index; i++)
                current = current.Next;
            return current;
        }

        // e) Методи ітерації списку, починаючи з останнього
        public Node GetInitialReversed() => _tail;
        public Node GetNextReversed(Node current) => current?.Previous;

        // f) Метод підрахунку елементів, що задовольняють умову
        public int CountByCondition(Func<SoftwareLicense, bool> condition)
        {
            int count = 0;
            Node current = _head;
            while (current != null)
            {
                if (condition(current.Data)) count++;
                current = current.Next;
            }
            return count;
        }

        // g) Пошук елементів згідно із завданням: Активні Enterprise ліцензії дорожче $1000
        public List<SoftwareLicense> SearchTargetLicenses()
        {
            List<SoftwareLicense> results = new List<SoftwareLicense>();
            Node current = _head;
            while (current != null)
            {
                if (current.Data.Active &&
                    current.Data.Type == LicenseType.Enterprise &&
                    current.Data.Cost > 1000m)
                {
                    results.Add(current.Data);
                }
                current = current.Next;
            }
            return results;
        }

        // Вивід списку у вигляді таблиці
        public void PrintTable()
        {
            Console.WriteLine("\n" + new string('-', 40));
            Console.WriteLine($"{"Тип",-12} | {"Вартість",-9} | {"Активна",-5}");
            Console.WriteLine(new string('-', 40));

            if (_head == null)
            {
                Console.WriteLine("Список порожній.");
            }
            else
            {
                Node current = _head;
                while (current != null)
                {
                    Console.WriteLine(current.Data.ToString());
                    current = current.Next;
                }
            }
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Загальна кількість: {Count}\n");
        }

        // Серіалізація
        public void Serialize(string filePath)
        {
            var list = new List<SoftwareLicense>();
            Node current = _head;
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        // Десеріалізація
        public void Deserialize(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Помилка: Файл для десеріалізації не знайдено.");

            string json = File.ReadAllText(filePath);
            var list = JsonSerializer.Deserialize<List<SoftwareLicense>>(json);

            // Очищуємо поточний список
            _head = _tail = null;
            _count = 0;

            if (list != null)
            {
                foreach (var item in list)
                {
                    // Додаємо в кінець для відновлення початкового стану
                    Node newNode = new Node(item);
                    if (_head == null)
                    {
                        _head = _tail = newNode;
                    }
                    else
                    {
                        _tail.Next = newNode;
                        newNode.Previous = _tail;
                        _tail = newNode;
                    }
                    _count++;
                }
            }
        }
    }

    // Головний клас з меню
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            LicenseList list = new LicenseList();
            string filePath = "licenses.json";

            // Демонстрація: початкове додавання елементів
            list.InsertMiddle(new SoftwareLicense(LicenseType.Standard, 500, true));
            list.InsertMiddle(new SoftwareLicense(LicenseType.Enterprise, 1500, true));
            list.InsertMiddle(new SoftwareLicense(LicenseType.Trial, 0, false));
            list.InsertMiddle(new SoftwareLicense(LicenseType.Enterprise, 1200, false));

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("=== КОНСОЛЬНЕ МЕНЮ ДВОЗВ'ЯЗНОГО СПИСКУ ===");
                Console.WriteLine("1. Додати елемент в середину списку");
                Console.WriteLine("2. Видалити елемент з початку");
                Console.WriteLine("3. Вивести список (таблиця)");
                Console.WriteLine("4. Знайти активні Enterprise дорожче $1000");
                Console.WriteLine("5. Змінити значення за індексом");
                Console.WriteLine("6. Ітерація списку з кінця");
                Console.WriteLine("7. Серіалізувати (зберегти) в файл");
                Console.WriteLine("8. Десеріалізувати (завантажити) з файлу");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("Типи: 0-Trial, 1-Standard, 2-Enterprise, 3-OpenSource");
                            Console.Write("Введіть номер типу: ");
                            LicenseType type = (LicenseType)int.Parse(Console.ReadLine());

                            Console.Write("Введіть вартість: ");
                            decimal cost = decimal.Parse(Console.ReadLine());

                            Console.Write("Активна? (true/false): ");
                            bool active = bool.Parse(Console.ReadLine());

                            list.InsertMiddle(new SoftwareLicense(type, cost, active));
                            Console.WriteLine("Елемент додано.");
                            list.PrintTable(); // Вивід оновленого списку
                            break;

                        case "2":
                            list.RemoveFirst();
                            Console.WriteLine("Перший елемент видалено.");
                            list.PrintTable();
                            break;

                        case "3":
                            list.PrintTable();
                            break;

                        case "4":
                            var results = list.SearchTargetLicenses();
                            Console.WriteLine("\nРезультати пошуку:");
                            if (results.Count == 0) Console.WriteLine("Нічого не знайдено.");
                            foreach (var r in results) Console.WriteLine(r);
                            Console.WriteLine();
                            break;

                        case "5":
                            Console.Write("Введіть індекс: ");
                            int idx = int.Parse(Console.ReadLine());
                            Console.Write("Нова вартість: ");
                            decimal newCost = decimal.Parse(Console.ReadLine());

                            SoftwareLicense updatedLic = list[idx];
                            updatedLic.Cost = newCost;
                            list[idx] = updatedLic; // Використання індексатора для запису

                            Console.WriteLine("Оновлено успішно.");
                            list.PrintTable();
                            break;

                        case "6":
                            Console.WriteLine("\nІтерація з кінця до початку:");
                            Node current = list.GetInitialReversed();
                            while (current != null)
                            {
                                Console.WriteLine(current.Data);
                                current = list.GetNextReversed(current);
                            }
                            Console.WriteLine();
                            break;

                        case "7":
                            list.Serialize(filePath);
                            Console.WriteLine($"Список збережено у файл {filePath}\n");
                            break;

                        case "8":
                            list.Deserialize(filePath);
                            Console.WriteLine($"Список завантажено з файлу {filePath}");
                            list.PrintTable();
                            break;

                        case "0":
                            isRunning = false;
                            break;

                        default:
                            Console.WriteLine("Невірний вибір. Спробуйте ще раз.\n");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n[ПОМИЛКА] Невірний формат вводу. Спробуйте ще раз.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ПОМИЛКА] {ex.Message}\n");
                }
            }
        }
    }
}