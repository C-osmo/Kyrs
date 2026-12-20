namespace BankApp
{
   
    public abstract class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; } = "";

   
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
    }
}