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
