using UnityEngine;
using UnityEditor;
using System.IO;

public class TreasureFolderImporter
{
    [MenuItem("Tools/Import Treasures From Folder")]
    public static void ImportTreasures()
    {
        string inputFolder = "Assets/_/Scripts/SO/Treasure/TreasureData";
        string outputFolder = "Assets/_/Scripts/SO/Treasure/TreasuresSO";

        if (!Directory.Exists(inputFolder))
            return;

        if (!Directory.Exists(outputFolder))
            Directory.CreateDirectory(outputFolder);

        string[] files = Directory.GetFiles(inputFolder, "*.txt");

        foreach (string file in files)
        {
            string[] lines = File.ReadAllLines(file);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] tokens = line.Split(' ');

                if (tokens.Length < 5)
                    continue;

                string id = tokens[0];
                ItemType type = (ItemType)System.Enum.Parse(typeof(ItemType), tokens[1], true);
                ERarity rarity = (ERarity)System.Enum.Parse(typeof(ERarity), tokens[2], true);

                float price = float.Parse(tokens[3]);
                float sell = float.Parse(tokens[4]);

                int morale = 0;
                if (type == ItemType.Food && tokens.Length >= 6)
                    morale = int.Parse(tokens[5]);

                string assetPath = outputFolder + "/" + type.ToString() + "/" + id + ".asset";
                if (File.Exists(assetPath))
                    continue;

                SO_Treasure treasure = ScriptableObject.CreateInstance<SO_Treasure>();

                treasure.id = id;
                treasure.displayName = id.Replace("_", " ");
                treasure.type = type;
                treasure.rarity = rarity;
                treasure.priceValue = price;
                treasure.sellValue = sell;
                treasure.fallbackColor = Random.ColorHSV();

                if (type == ItemType.Food)
                    treasure.moraleGain = morale;

                AssetDatabase.CreateAsset(treasure, assetPath);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
