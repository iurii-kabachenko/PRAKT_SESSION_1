using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InternetProviderApp
{
    public interface IDisplayable
    {
        void DisplayInfo();
    }

    public class Tariff : IDisplayable
    {
        public string Name { get; set; }
        public decimal MonthlyPrice { get; set; }

        public Tariff(string name, decimal monthlyPrice)
        {
            Name = name;
            MonthlyPrice = monthlyPrice;
        }

        public Tariff() { }

        public void DisplayInfo()
        {
            Console.WriteLine($"  -> Тариф: {Name.PadRight(15)} | {MonthlyPrice} грн/міс");
        }
    }

    public class Client : IDisplayable, IComparable<Client>
    {
        public string FullName { get; set; }
        public Tariff ClientTariff { get; set; }
        public double ConsumedTrafficMb { get; set; }

        public Client(string fullName, Tariff tariff)
        {
            FullName = fullName;
            ClientTariff = tariff;
            ConsumedTrafficMb = 0;
        }

        public Client() { }

        public void AddTraffic(double mb)
        {
            if (mb > 0) ConsumedTrafficMb += mb;
        }

        public decimal TotalPayment => ClientTariff != null ? ClientTariff.MonthlyPrice : 0;

        public void DisplayInfo()
        {
            Console.WriteLine($"  -> {FullName.PadRight(20)} | Тариф: {ClientTariff?.Name.PadRight(10)} | Трафік: {ConsumedTrafficMb,8} МБ | До сплати: {TotalPayment} грн");
        }

        public int CompareTo(Client other)
        {
            if (other == null) return 1;
            return this.TotalPayment.CompareTo(other.TotalPayment);
        }
    }

    public static class DataManager
    {
        private const string FileName = "provider_data.json";

        public class AppData
        {
            public List<Tariff> Tariffs { get; set; } = new List<Tariff>();
            public List<Client> Clients { get; set; } = new List<Client>();
        }

        public static void SaveData(List<Tariff> tariffs, List<Client> clients)
        {
            var data = new AppData { Tariffs = tariffs, Clients = clients };
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(FileName, jsonString);
        }

        public static AppData LoadData()
        {
            if (!File.Exists(FileName))
            {
                return new AppData();
            }

            string jsonString = File.ReadAllText(FileName);
            try
            {
                return JsonSerializer.Deserialize<AppData>(jsonString);
            }
            catch
            {
                return new AppData();
            }
        }
    }

    class Program
    {
        static List<Tariff> tariffs = new List<Tariff>();
        static List<Client> clients = new List<Client>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var data = DataManager.LoadData();
            tariffs = data.Tariffs;
            clients = data.Clients;

            bool running = true;

            while (running)
            {
                Console.Clear();
                DrawMenu();
                Console.Write("  Оберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTariff();
                        break;
                    case "2":
                        RegisterClient();
                        break;
                    case "3":
                        AddTrafficToClient();
                        break;
                    case "4":
                        CalculateTotalIncome();
                        break;
                    case "5":
                        FindTopPayer();
                        break;
                    case "6":
                        ShowAllData();
                        break;
                    case "7":
                        DataManager.SaveData(tariffs, clients);
                        DrawSuccess("Дані збережено. До побачення!");
                        running = false;
                        break;
                    default:
                        DrawError("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\n  Натисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }
            }
        }

        // --- UI DRAWING METHODS ---

        static void DrawMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║             ІС ІНТЕРНЕТ-ПРОВАЙДЕР              ║");
            Console.WriteLine("╠════════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Введення тарифів                            ║");
            Console.WriteLine("║ 2. Реєстрація користувача                      ║");
            Console.WriteLine("║ 3. Введення даних про спожитий трафік          ║");
            Console.WriteLine("║ 4. Підрахунок загальної вартості послуг        ║");
            Console.WriteLine("║ 5. Пошук клієнта з найбільшою оплатою          ║");
            Console.WriteLine("║ 6. Показати всі дані                           ║");
            Console.WriteLine("║ 7. Зберегти та вийти                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        static void DrawHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine($"║ {title.PadRight(46)} ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        static void DrawSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [OK] {message}");
            Console.ResetColor();
        }

        static void DrawError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [!] {message}");
            Console.ResetColor();
        }

        // --- LOGIC METHODS ---

        static void AddTariff()
        {
            DrawHeader("Додавання тарифу");
            Console.Write("  Введіть назву тарифу: ");
            string name = Console.ReadLine();
            Console.Write("  Введіть вартість (грн/міс): ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                tariffs.Add(new Tariff(name, price));
                DrawSuccess("Тариф успішно додано.");
            }
            else
            {
                DrawError("Помилка введення ціни.");
            }
        }

        static void RegisterClient()
        {
            DrawHeader("Реєстрація клієнта");
            if (tariffs.Count == 0)
            {
                DrawError("Спочатку створіть хоча б один тариф!");
                return;
            }

            Console.Write("  Введіть ПІБ клієнта: ");
            string name = Console.ReadLine();

            Console.WriteLine("\n  Доступні тарифи:");
            for (int i = 0; i < tariffs.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {tariffs[i].Name} ({tariffs[i].MonthlyPrice} грн)");
            }

            Console.Write("\n  Номер тарифу: ");
            if (int.TryParse(Console.ReadLine(), out int tariffIndex) && tariffIndex > 0 && tariffIndex <= tariffs.Count)
            {
                clients.Add(new Client(name, tariffs[tariffIndex - 1]));
                DrawSuccess("Клієнта зареєстровано.");
            }
            else
            {
                DrawError("Невірний номер тарифу.");
            }
        }

        static void AddTrafficToClient()
        {
            DrawHeader("Додавання трафіку");
            if (clients.Count == 0)
            {
                DrawError("Немає зареєстрованих клієнтів.");
                return;
            }

            for (int i = 0; i < clients.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {clients[i].FullName}");
            }

            Console.Write("\n  Оберіть номер клієнта: ");
            if (int.TryParse(Console.ReadLine(), out int clientIndex) && clientIndex > 0 && clientIndex <= clients.Count)
            {
                Console.Write("  Введіть обсяг трафіку (МБ): ");
                if (double.TryParse(Console.ReadLine(), out double mb))
                {
                    clients[clientIndex - 1].AddTraffic(mb);
                    DrawSuccess("Трафік додано.");
                }
                else
                {
                    DrawError("Помилка введення числа.");
                }
            }
            else
            {
                DrawError("Клієнта не знайдено.");
            }
        }

        static void CalculateTotalIncome()
        {
            DrawHeader("Фінансовий звіт");
            decimal total = 0;
            foreach (var client in clients)
            {
                total += client.TotalPayment;
            }
            Console.WriteLine($"  Загальна вартість послуг: {total} грн");
        }

        static void FindTopPayer()
        {
            DrawHeader("VIP Клієнт");
            if (clients.Count == 0)
            {
                DrawError("Клієнтів немає.");
                return;
            }

            var topClient = clients.OrderByDescending(c => c.TotalPayment).FirstOrDefault();

            if (topClient != null)
            {
                Console.WriteLine("  Клієнт, який сплатив найбільше:");
                topClient.DisplayInfo();
            }
        }

        static void ShowAllData()
        {
            DrawHeader("База даних");
            Console.WriteLine("  --- Тарифи ---");
            if (tariffs.Count == 0) Console.WriteLine("  (Пусто)");
            foreach (var t in tariffs) t.DisplayInfo();

            Console.WriteLine("\n  --- Клієнти ---");
            if (clients.Count == 0) Console.WriteLine("  (Пусто)");
            foreach (var c in clients) c.DisplayInfo();
        }
    }
}