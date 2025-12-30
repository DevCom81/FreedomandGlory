# Système de Sauvegarde - Guide d'utilisation

## 📁 Structure

Tous les fichiers sont dans `Assets/_/Scripts/SaveSystem/`

## 🚀 Démarrage rapide

### 1. Ajouter SaveManager à la scène

1. Créer un GameObject vide nommé "SaveManager"
2. Ajouter le composant `SaveManager`
3. Le SaveManager est un singleton et persiste entre les scènes (DontDestroyOnLoad)

### 2. Créer un Adapter pour votre système

Exemple avec `BoatSaveAdapter` :

```csharp
public class MonSystemeSaveAdapter : MonoBehaviour, ISaveable
{
    public void SaveData(SaveData data)
    {
        // Sauvegarder vos données dans data.settings, data.boat, etc.
    }

    public void LoadData(SaveData data)
    {
        // Charger vos données depuis data.settings, data.boat, etc.
    }
}
```

### 3. Utiliser le système

```csharp
// Sauvegarder
SaveManager.Instance.Save();

// Charger
SaveManager.Instance.Load();

// Nouvelle partie
SaveManager.Instance.NewGame();
```

## 📋 Fichiers créés

- **SaveData.cs** : Classe racine contenant toutes les données
- **SettingsSaveData.cs** : Paramètres utilisateur
- **BoatSaveData.cs** : Données du bateau
- **CrewSaveData.cs** : Données de l'équipage
- **OfficerSaveData.cs** : Données d'un officier
- **NarrativeSaveData.cs** : Données de narration
- **ISaveable.cs** : Interface à implémenter
- **SaveManager.cs** : Manager principal (singleton)
- **SaveFileHandler.cs** : Gestion des fichiers JSON
- **BoatSaveAdapter.cs** : Exemple d'intégration

## ⚠️ Contraintes respectées

✅ Aucun fichier ne dépasse 200 lignes
✅ Pas de ScriptableObjects sérialisés directement (utilise IDs/strings)
✅ JSON via JsonUtility
✅ Séparation claire Data / Logic / Managers
✅ Code extensible et commenté

## 🔧 Extension du système

Pour ajouter un nouveau système à sauvegarder :

1. Créer une nouvelle classe `XxxSaveData` dans SaveData.cs
2. Ajouter un champ `public XxxSaveData xxx = new XxxSaveData();` dans SaveData
3. Créer un `XxxSaveAdapter` qui implémente `ISaveable`
4. Le SaveManager trouvera automatiquement tous les ISaveable

## 📝 Notes importantes

- Les ScriptableObjects sont référencés par ID (string), jamais directement
- Tous les SaveData ont une méthode `Clone()` pour créer des copies
- Le SaveManager trouve automatiquement tous les objets ISaveable dans la scène
- Appeler `RefreshSaveableObjects()` après avoir chargé une nouvelle scène

