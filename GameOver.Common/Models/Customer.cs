namespace GameOver.Common.Models;

public class Customer : Person
{
    public static readonly decimal MinTopUp;

    public static readonly decimal UahPerBonusPoint;

    static Customer()
    {
        MinTopUp = 50m;
        UahPerBonusPoint = 100m;
    }

    private static readonly string[] FirstNames =
        { "Олександр", "Марія", "Андрій", "Олена", "Дмитро", "Софія", "Максим", "Анна", "Іван", "Катерина" };

    private static readonly string[] LastNames =
        { "Шевченко", "Коваленко", "Бондаренко", "Ткаченко", "Кравченко", "Мельник", "Олійник", "Поліщук", "Савчук", "Лисенко" };

    public decimal Balance { get; set; }
    public int BonusPoints { get; set; }
    public List<Guid> OwnedProductIds { get; set; } = new();

    public event Action<Customer, decimal, decimal>? BalanceChanged;

    public Customer()
    {
    }

    public Customer(string firstName, string lastName, string email, decimal balance)
        : base(firstName, lastName, email)
    {
        Balance = balance;
    }

    public static Customer CreateNew()
    {
        var random = Random.Shared;
        string firstName = FirstNames[random.Next(FirstNames.Length)];
        string lastName = LastNames[random.Next(LastNames.Length)];
        string email = $"user{random.Next(1000, 100000)}@example.com";
        decimal balance = Math.Round((decimal)(random.NextDouble() * 50000), 2);

        return new Customer(firstName, lastName, email, balance)
        {
            BonusPoints = random.Next(0, 500)
        };
    }

    public void TopUp(decimal amount)
    {
        if (amount < MinTopUp)
        {
            throw new ArgumentOutOfRangeException(nameof(amount),
                $"Мінімальна сума поповнення — {MinTopUp} {Product.Currency}.");
        }

        ChangeBalance(Balance + amount);
    }

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InvalidOperationException(
                $"Недостатньо коштів у {FullName}: потрібно {amount:F2}, на балансі {Balance:F2} {Product.Currency}.");
        }

        ChangeBalance(Balance - amount);
    }

    public int AddBonusForPurchase(decimal purchaseAmount)
    {
        int points = (int)(purchaseAmount / UahPerBonusPoint);
        BonusPoints += points;
        return points;
    }

    private void ChangeBalance(decimal newBalance)
    {
        decimal oldBalance = Balance;
        Balance = newBalance;
        BalanceChanged?.Invoke(this, oldBalance, newBalance);
    }

    public override string GetRole() => "покупець";

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, баланс: {Balance:F2} {Product.Currency}, бонуси: {BonusPoints}, " +
               $"куплено товарів: {OwnedProductIds.Count}";
    }
}
