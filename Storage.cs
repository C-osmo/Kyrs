using System.Text.Json;
using static BankApp.BankAccount;

namespace BankApp
{
    
    public class SaveData
    {
        public List<SimpleAccount> Simple { get; set; } = new List<SimpleAccount>();
        public List<SavingsAccount> Savings { get; set; } = new List<SavingsAccount>();
    }

    public static class Storage
    {
        private static string path = "bank.json";

        public static void Save(List<BankAccount> accounts)
        {
            SaveData data = new SaveData();
            foreach (BankAccount a in accounts)
            {
                if (a is SavingsAccount)
                    data.Savings.Add((SavingsAccount)a);
                else
                    data.Simple.Add((SimpleAccount)a);
            }
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static List<BankAccount> Load()
        {
            List<BankAccount> accounts = new List<BankAccount>();
            if (!File.Exists(path))
                return accounts;
            try
            {
                SaveData data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path));
                if (data != null)
                {
                    accounts.AddRange(data.Simple);
                    accounts.AddRange(data.Savings);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Файл данных повреждён, начинаем с пустого списка.");
            }
            return accounts;
        }
    }
}