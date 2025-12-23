using System;

public static class Money
{
    private const int initialMoney = 3000;
    private static int currentMoney;

    public static event Action<int, int> OnMoneyChanged;
    public static event Action OnTransactionFailed;

    static Money()
    {
        currentMoney = initialMoney;
    }

    public static int GetMoney()
    {
        return currentMoney;
    }

    public static void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        currentMoney += amount;
        OnMoneyChanged?.Invoke(currentMoney, amount);
    }

    public static bool TryRemoveMoney(int amount)
    {
        if (amount < 0)
            return false;

        if (currentMoney < amount)
        {
            OnTransactionFailed?.Invoke();
            return false;
        }

        currentMoney -= amount;
        OnMoneyChanged?.Invoke(currentMoney, -amount);
        return true;
    }
}
