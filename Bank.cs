using static BankApp.BankAccount;

namespace BankApp
{
   
    public class Bank
    {
        private List<BankAccount> accounts = new List<BankAccount>();
        public Bank()
        {
           accounts = Storage.Load();
        }
        public BankAccount CreateAccount(string owner, bool isSavings, decimal rate)
        {
            int id = accounts.Count + 1;
            BankAccount account;
            if (isSavings)
                account = new SavingsAccount { Id = id, Owner = owner, Rate = rate };
            else
                account = new SimpleAccount { Id = id, Owner = owner };
            accounts.Add(account);
            Save();
            return account;
        }

        public BankAccount Find(int id)
        {
            foreach (BankAccount a in accounts)
                if (a.Id == id)
                    return a;
            throw new InvalidOperationException("Счёт с номером " + id + " не найден.");
        }

        public void Transfer(int fromId, int toId, decimal amount)
        {
            BankAccount from = Find(fromId);
            BankAccount to = Find(toId);
            if (from.Id == to.Id)
                throw new InvalidOperationException("Нельзя переводить деньги на тот же счёт.");
            from.Withdraw(amount, "Перевод на счёт " + to.Id);
            to.Deposit(amount, "Перевод со счёта " + from.Id);
            Save();

        }
        public List<BankAccount> Search(string name)
        {
            List<BankAccount> result = new List<BankAccount>();
            foreach (BankAccount a in accounts)
                if (a.Owner.ToLower().Contains(name.ToLower()))
                    result.Add(a);
            return result;
        }

     
        public List<BankAccount> GetSortedByBalance()
        {
            return accounts.OrderByDescending(a => a.Balance).ToList();
        }
        public void Save()
        {
            Storage.Save(accounts);
        }
    }
}