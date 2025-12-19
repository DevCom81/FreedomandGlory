using UnityEngine;
using System.Collections.Generic;

public class CharacterScrollView : MonoBehaviour
{
    public static CharacterScrollView Instance;

    public Transform content;
    public CharacterScrollItem itemPrefab;
    public List<CharacterData> allCharacters;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        foreach (var character in allCharacters)
        {
            if (CrewManagerSelection.Instance.IsCharacterSelected(character))
                continue;

            var item = Instantiate(itemPrefab, content);
            item.Setup(character);
        }
    }
}
