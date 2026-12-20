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
                Console.WriteLine("1 - создать счёт");
                Console.WriteLine("2 - все счета (сортировка по балансу)");
                Console.WriteLine("0 - выход");

                int choice = ReadInt("Ваш выбор: ", 0, 2);
                if (choice == 0)
                    break;

                try
                {
                    if (choice == 1) CreateAccount(bank);
                    else if (choice == 2) ShowAll(bank);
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