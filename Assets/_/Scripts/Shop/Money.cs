using System;

public static class Money
{
    private static int currentMoney;

    public static event Action<int> OnMoneyChanged;

    public static int GetMoney()
    {
        return currentMoney;
    }

    public static void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        currentMoney += amount;
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public static bool TryRemoveMoney(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentMoney < amount)
            return false;

        currentMoney -= amount;
        OnMoneyChanged?.Invoke(currentMoney);
        return true;
    }

    public static void SetMoney(int amount)
    {
        currentMoney = amount < 0 ? 0 : amount;
        OnMoneyChanged?.Invoke(currentMoney);
    }
}
