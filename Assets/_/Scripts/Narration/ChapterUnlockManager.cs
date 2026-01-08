using System.Collections.Generic;
using SaveSystem;
using UnityEngine;

public class ChapterUnlockManager : MonoBehaviour, ISaveable
{
    [SerializeField] private List<ChapterItem> chapterItems = new List<ChapterItem>();

    private void Awake()
    {
        if (chapterItems.Count == 0)
            chapterItems.AddRange(GetComponentsInChildren<ChapterItem>(true));
    }

    public void Unlock(string chapterID)
    {
        if (string.IsNullOrEmpty(chapterID)) return;

        foreach (var item in chapterItems)
        {
            if (item != null && item.chapterID == chapterID)
            {
                item.locked = false;
                item.UpdateLockedIndicator();
            }
        }
    }

    public void SaveData(SaveData data)
    {
        if (data == null) return;
        if (data.narrative == null) return;

        data.narrative.unlockedChapterIDs ??= new List<string>();
        data.narrative.unlockedChapterIDs.Clear();

        foreach (var item in chapterItems)
        {
            if (item == null) continue;
            if (!item.locked && !string.IsNullOrEmpty(item.chapterID))
                data.narrative.unlockedChapterIDs.Add(item.chapterID);
        }
    }

    public void LoadData(SaveData data)
    {
        if (data?.narrative?.unlockedChapterIDs == null) return;

        var unlocked = new HashSet<string>(data.narrative.unlockedChapterIDs);

        foreach (var item in chapterItems)
        {
            if (item == null) continue;

            bool isUnlocked = !string.IsNullOrEmpty(item.chapterID) && unlocked.Contains(item.chapterID);
            item.locked = !isUnlocked;
            item.UpdateLockedIndicator();
        }
    }
}