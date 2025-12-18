# Guide d'installation - Système de récompenses de combat dans le journal

## Vue d'ensemble

Ce système permet de tracker et d'afficher les objets reçus lors des victoires en combat dans le journal.

## Composants créés

1. **CombatRewardTracker.cs** - Manager singleton qui track les objets reçus
2. **CombatRewardsUI.cs** - UI pour afficher les objets dans un Horizontal Layout Group
3. **RewardItemView.cs** - Composant pour afficher un objet individuel
4. **CombatRewardsJournalPage.cs** - Script d'intégration pour une page du journal

## Installation dans Unity

### Étape 1 : Créer le prefab d'objet de récompense

1. Créez un nouveau GameObject dans votre hiérarchie
2. Ajoutez le composant `RewardItemView`
3. Structure recommandée :
   ```
   RewardItem (GameObject)
   ├── Icon (Image) - L'icône de l'objet
   ├── Name (TextMeshProUGUI) - Le nom de l'objet
   └── QuantityBadge (GameObject)
       └── QuantityText (TextMeshProUGUI) - La quantité
   ```
4. Configurez les références dans `RewardItemView` :
   - `itemIcon` → Image de l'icône
   - `itemNameText` → TextMeshProUGUI du nom
   - `quantityText` → TextMeshProUGUI de la quantité
   - `quantityBadge` → GameObject du badge (optionnel)
5. Sauvegardez comme prefab : `RewardItemPrefab`

### Étape 2 : Créer l'UI dans le journal

1. Ouvrez votre page de journal (ou créez-en une nouvelle)
2. Créez un GameObject avec un `Horizontal Layout Group` :
   ```
   CombatRewardsSection (GameObject avec Horizontal Layout Group)
   ├── Title (TextMeshProUGUI) - Optionnel
   └── RewardsContainer (GameObject) - Parent pour les objets
   ```
3. Ajoutez le composant `CombatRewardsUI` au GameObject parent
4. Configurez les références :
   - `rewardsContainer` → Le Transform du Horizontal Layout Group
   - `rewardItemPrefab` → Le prefab créé à l'étape 1
   - `availableItemList` → Votre AvailableItemList ScriptableObject
   - `titleText` → Le TextMeshProUGUI du titre (optionnel)
5. Options :
   - `showAllRewards` : true pour afficher tous les objets reçus, false pour seulement la dernière victoire

### Étape 3 : Intégration dans le système de journal

1. Ajoutez le composant `CombatRewardsJournalPage` à votre page de journal
2. Référencez le `CombatRewardsUI` dans le champ `combatRewardsUI`

### Étape 4 : Vérifier le CombatRewardTracker

Le `CombatRewardTracker` est un singleton qui se crée automatiquement. Il est déjà intégré dans :
- `FightManager` : Démarre le tracking au début du combat et le finalise à la fin
- `PassageParser` : Enregistre les objets ajoutés via l'effet `AddItem`

## Utilisation

### Dans les passages de dialogue (Twine)

Quand vous ajoutez des objets après une victoire, utilisez l'effet existant :
```
[=>AddItem:itemId,quantity]
```

Exemple :
```
[=>AddItem:Gold,100]
[=>AddItem:Cannonball,50]
```

Les objets seront automatiquement trackés et affichés dans le journal.

### Rafraîchir manuellement l'affichage

Si vous voulez rafraîchir l'affichage manuellement :
```csharp
CombatRewardsUI rewardsUI = GetComponent<CombatRewardsUI>();
rewardsUI.RefreshRewardsDisplay();
```

## Personnalisation

### Afficher seulement la dernière victoire

Dans `CombatRewardsUI`, mettez `showAllRewards` à `false`.

### Changer le format du titre

Modifiez `titleTextFormat` dans `CombatRewardsUI`.

### Style des objets

Modifiez le prefab `RewardItemPrefab` pour changer l'apparence des objets affichés.

## Notes importantes

- Le système track automatiquement les objets ajoutés via `AddItem` dans les passages de victoire
- Les objets sont sauvegardés seulement en cas de victoire
- Le tracker persiste entre les scènes grâce à `DontDestroyOnLoad`
- Pour réinitialiser les récompenses : `CombatRewardTracker.Instance.ClearAllRewards()`
