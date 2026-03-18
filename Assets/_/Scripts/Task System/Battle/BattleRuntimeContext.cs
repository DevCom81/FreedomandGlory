public static class BattleRuntimeContext
{
    private static BattleTag _pendingBattleTag = BattleTag.Default;

    public static void SetPendingBattleTag(BattleTag tag)
    {
        _pendingBattleTag = tag;
    }

    public static BattleTag PeekPendingBattleTag()
    {
        return _pendingBattleTag;
    }

    public static BattleTag ConsumePendingBattleTag()
    {
        BattleTag tag = _pendingBattleTag;
        _pendingBattleTag = BattleTag.Default;
        return tag;
    }
}

