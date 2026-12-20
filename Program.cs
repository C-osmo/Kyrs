using static BankApp.BankAccount;

namespace BankApp
{
    public class Program
    {
        public static void Main()
        {
            Bank bank = new Bank();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== БАНКОВСКИЕ СЧЕТА =====");
                Console.WriteLine("0 - выход");
                Console.WriteLine("1 - создать счёт");
                Console.WriteLine("2 - все счета (сортировка по балансу)");
               
                Console.WriteLine("3 - поиск по имени владельца");
                Console.WriteLine("4 - пополнить");
                Console.WriteLine("5 - снять");
                Console.WriteLine("6 - перевод между счетами");
                Console.WriteLine("7 - текущий баланс");
                Console.WriteLine("8 - история операций");
                Console.WriteLine("9 - выписка по счёту");
                Console.WriteLine("10 - начислить проценты (сберегательный)");

                int choice = ReadInt("Ваш выбор: ", 0, 10);
                if (choice == 0)
                    break;

                try
                {
                    if (choice == 1) CreateAccount(bank);
                    else if (choice == 2) ShowAll(bank);
                    else if (choice == 3) Search(bank);
                    else if (choice == 4) Deposit(bank);
                    else if (choice == 5) Withdraw(bank);
                    else if (choice == 6) Transfer(bank);
                    else if (choice == 7) ShowBalance(bank);
                    else if (choice == 8) ShowHistory(bank);
                    else if (choice == 9) Statement(bank);
                    else if (choice == 10) AddInterest(bank);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Непредвиденная ошибка: " + ex.Message);
                }
            }

            Console.WriteLine("Выход. Данные сохранены.");
        }

        static BankAccount ChooseAccount(Bank bank)
        {
           int id = ReadInt("Номер счёта: ", 1, int.MaxValue);
            return bank.Find(id);
        }
        static void CreateAccount(Bank bank)
        {
            string owner = ReadString("ФИО владельца: ");
            int type = ReadInt("Тип счёта (1 - обычный, 2 - сберегательный): ", 1, 2);
            decimal rate = 0;
            if (type == 2)
                rate = ReadDecimal("Процентная ставка (%): ");
            BankAccount a = bank.CreateAccount(owner, type == 2, rate);
            Console.WriteLine("Создан: " + a.GetInfo());
        }

        static void ShowAll(Bank bank)
        {
            List<BankAccount> list = bank.GetSortedByBalance();
            if (list.Count == 0)
            {
                Console.WriteLine("Счетов пока нет.");
                return;
            }
            foreach (BankAccount a in list)
                Console.WriteLine(a.GetInfo());
        }
        static void Search(Bank bank)
        {
            string name = ReadString("Фрагмент имени: ");
            List<BankAccount> found = bank.Search(name);
            if (found.Count == 0)
                Console.WriteLine("Ничего не найдено.");
            foreach (BankAccount a in found)
                Console.WriteLine(a.GetInfo());
        }

        static void Deposit(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            decimal amount = ReadDecimal("Сумма пополнения: ");
            a.Deposit(amount, "Пополнение");
            bank.Save();
            Console.WriteLine("Готово. Баланс: " + a.Balance.ToString("F2"));
        }

        static void Withdraw(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            decimal amount = ReadDecimal("Сумма снятия: ");
            a.Withdraw(amount, "Снятие");
            bank.Save();
            Console.WriteLine("Готово. Баланс: " + a.Balance.ToString("F2"));
        }

        static void Transfer(Bank bank)
        {
            Console.WriteLine("Счёт отправителя:");
            BankAccount from = ChooseAccount(bank);
            Console.WriteLine("Счёт получателя:");
            BankAccount to = ChooseAccount(bank);
            decimal amount = ReadDecimal("Сумма перевода: ");
            bank.Transfer(from.Id, to.Id, amount);
            Console.WriteLine("Перевод выполнен.");
        }

        static void ShowBalance(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            Console.WriteLine(a.GetInfo());
        }

        static void ShowHistory(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            if (a.History.Count == 0)
            {
                Console.WriteLine("Операций не было.");
                return;
            }
            foreach (string line in a.History)
                Console.WriteLine(line);
        }

        static void Statement(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            List<string> lines = new List<string>();
            lines.Add("ВЫПИСКА ПО СЧЁТУ " + a.Id);
            lines.Add(a.GetInfo());
            lines.Add("----------------------------");
            lines.AddRange(a.History);
            lines.Add("----------------------------");
            lines.Add("Текущий баланс: " + a.Balance.ToString("F2"));
            foreach (string line in lines)
                Console.WriteLine(line);
            string file = "vypiska_" + a.Id + ".txt";
            File.WriteAllLines(file, lines);
            Console.WriteLine("Выписка сохранена в файл " + file);
        }

        static void AddInterest(Bank bank)
        {
            BankAccount a = ChooseAccount(bank);
            if (a is SavingsAccount savings)
            {
                savings.AddInterest();
                bank.Save();
                Console.WriteLine("Проценты начислены. Баланс: " + a.Balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Это не сберегательный счёт.");
            }
        }

        static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Пустое значение, попробуйте ещё раз.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine("Нужно целое число от " + min + " до " + max + ".");
            }
        }

        static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
                    return value;
                Console.WriteLine("Нужно число больше нуля (например 100,50).");
            }
        }
    }
}