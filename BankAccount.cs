using System.Text.Json.Serialization;
namespace BankApp
{
   
    public abstract class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; } = "";

        [JsonInclude]
        public decimal Balance { get; private set; }

        public List<string> History { get; set; } = new List<string>();

     
        public bool CanWithdraw(decimal amount)
        {
            return amount <= Balance;
        }

        public void Deposit(decimal amount, string comment)
        {
            Balance += amount;
            History.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " | " + comment + " | +" + amount);
        }

        public void Withdraw(decimal amount, string comment)
        {
            if (!CanWithdraw(amount))
                throw new InvalidOperationException("Недостаточно средств на счёте " + Id);
            Balance -= amount;
            History.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " | " + comment + " | -" + amount);
        }

        
        public abstract string GetInfo();
       
        public class SimpleAccount : BankAccount
        {
            public override string GetInfo()
            {
                return "Счёт " + Id + " | " + Owner + " | обычный | баланс: " + Balance.ToString("F2");
            }
        }

        
        public class SavingsAccount : BankAccount
        {
            public decimal Rate { get; set; }

            public override string GetInfo()
            {
                return "Счёт " + Id + " | " + Owner + " | сберегательный (" + Rate + "%) | баланс: " + Balance.ToString("F2");
            }

            public void AddInterest()
            {
                decimal percent = Math.Round(Balance * Rate / 100, 2);
                if (percent > 0)
                    Deposit(percent, "Начисление процентов");
            }
        }
    }
}