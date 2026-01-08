using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EBattleResult
{
    NOT_STARTED,
    VICTORY,
    DEFEAT
}
[CreateAssetMenu(fileName = "BattleResult", menuName = "Pillow/Narration/BattleResult", order = 1)]
public class SO_BattleResult : ScriptableObject
{
    public string BattleID;
    public EBattleResult Result = EBattleResult.NOT_STARTED;
    public string VictoryPassageID;
    public string DefeatPassageID;
}
