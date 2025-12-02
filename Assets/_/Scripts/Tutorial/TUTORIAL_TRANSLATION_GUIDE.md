# Guide d'Application de la Traduction au Tutoriel

Ce guide explique étape par étape comment appliquer le système de traduction aux étapes du tutoriel.

## 📋 Vue d'ensemble

Le système de tutoriel utilise maintenant le système **SimpleLocalization** pour traduire automatiquement les instructions des étapes. Chaque étape peut avoir :
- Une **clé de localisation** (prioritaire) : le texte sera traduit automatiquement
- Un **texte d'instruction direct** (fallback) : utilisé si aucune clé n'est définie

## 🔧 Étape 1 : Modifications du Code (DÉJÀ FAIT)

Le code a été modifié pour supporter la traduction :
- ✅ Ajout du champ `localizationKey` dans `TutorialStep`
- ✅ Intégration de `LocalizationManager.Localize()`
- ✅ Mise à jour automatique lors du changement de langue
- ✅ Fallback sur le texte direct si la clé n'existe pas

## 📝 Étape 2 : Ajouter les Clés de Traduction dans les Fichiers CSV

### 2.1 Ouvrir le fichier CSV de traduction

1. Ouvrir le fichier : `Assets/Resources/Internationalization/General.csv` (ou créer un nouveau fichier `Tutorial.csv`)

### 2.2 Ajouter les clés de traduction

Ajoutez les lignes suivantes dans votre fichier CSV :

```csv
Key,English,French
Tutorial.Welcome,Bienvenue dans le tutoriel !,Welcome to the tutorial!
Tutorial.SelectCrew,👉 Clique sur un matelot.,👉 Click on a crew member.
Tutorial.MoveCrew,👉 Déplace ce matelot en cliquant à un autre endroit.,👉 Move this crew member by clicking somewhere else.
Tutorial.PickupPlank,👉 Prends des planches.,👉 Pick up some planks.
Tutorial.RepairLeak,👉 Une fuite vient d'apparaître ! Clique dessus pour la réparer.,👉 A leak has appeared! Click on it to repair it.
Tutorial.PickupWater,👉 Prends un seau d'eau.,👉 Pick up a water bucket.
Tutorial.ExtinguishFire,👉 Un incendie vient d'apparaître ! Clique dessus pour l'éteindre.,👉 A fire has appeared! Click on it to extinguish it.
Tutorial.PickupCannonball,👉 Prends un boulet de canon.,👉 Pick up a cannonball.
Tutorial.FireCannon,👉 Tire au canon en cliquant dessus.,👉 Fire the cannon by clicking on it.
Tutorial.FinalStep,🎉 Fin du tutoriel, à vous de jouer !,🎉 Tutorial complete, have fun!
```

**Note importante** : 
- La première colonne est la **clé** (Key)
- Les colonnes suivantes sont les **langues** (English, French, etc.)
- Les sauts de ligne dans les textes doivent être entre guillemets doubles : `"Ligne 1\nLigne 2"`

### 2.3 Format alternatif avec sauts de ligne

Si vous avez besoin de sauts de ligne dans vos textes, utilisez ce format :

```csv
Key,English,French
Tutorial.RepairLeak,"👉 Une fuite vient d'apparaître !\nClique dessus pour la réparer.","👉 A leak has appeared!\nClick on it to repair it."
```

## 🎮 Étape 3 : Configurer les Étapes dans Unity

### 3.1 Ouvrir la scène Tutorial

1. Ouvrir la scène `Tutorial` dans Unity
2. Sélectionner le GameObject `TutorialSystem` (ou celui qui contient le `TutorialManager`)

### 3.2 Configurer chaque étape

Pour chaque étape dans la liste `Steps` du `TutorialManager` :

#### Option A : Utiliser la traduction (RECOMMANDÉ)

1. **Laisser le champ `Instruction` vide** (ou avec un texte de fallback)
2. **Remplir le champ `Localization Key`** avec la clé correspondante :
   - Step 1 (SelectCrew) : `Tutorial.SelectCrew`
   - Step 2 (MoveCrew) : `Tutorial.MoveCrew`
   - Step 3 (PickupPlank) : `Tutorial.PickupPlank`
   - Step 4 (RepairLeak) : `Tutorial.RepairLeak`
   - Step 5 (PickupWater) : `Tutorial.PickupWater`
   - Step 6 (ExtinguishFire) : `Tutorial.ExtinguishFire`
   - Step 7 (PickupCannonball) : `Tutorial.PickupCannonball`
   - Step 8 (FireCannon) : `Tutorial.FireCannon`

#### Option B : Utiliser le texte direct (fallback)

1. **Remplir le champ `Instruction`** avec le texte français
2. **Laisser le champ `Localization Key` vide**

### 3.3 Configuration de l'étape finale

Pour le texte final (`Final Step Text`) :
- Si vous utilisez un TextMeshPro séparé, vous pouvez utiliser le composant `LocalizedText` directement
- Ou ajouter la clé `Tutorial.FinalStep` dans votre système de traduction

## ✅ Étape 4 : Vérification

### 4.1 Tester dans Unity

1. **Lancer la scène Tutorial**
2. **Vérifier que les textes s'affichent correctement** selon la langue sélectionnée
3. **Changer la langue** via le `LanguageSwitcher` et vérifier que les textes se mettent à jour

### 4.2 Vérifier les logs

Dans la Console Unity, vous devriez voir :
- `[TutorialManager] Using localized text for step 'SelectCrew' with key 'Tutorial.SelectCrew'`
- Si une clé n'existe pas : `[TutorialManager] Localization key 'Tutorial.XXX' not found...`

## 🔄 Étape 5 : Ajouter de Nouvelles Langues

Pour ajouter une nouvelle langue (ex: Espagnol) :

1. **Ajouter la colonne dans le CSV** :
```csv
Key,English,French,Spanish
Tutorial.SelectCrew,👉 Click on a crew member.,👉 Clique sur un matelot.,👉 Haz clic en un tripulante.
```

2. **Le système détectera automatiquement** la nouvelle langue si elle est configurée dans `InternationalizationManager`

## 📋 Résumé des Clés de Traduction

| Étape | Step Name | Localization Key | Texte FR | Texte EN |
|-------|-----------|------------------|----------|----------|
| 1 | SelectCrew | `Tutorial.SelectCrew` | 👉 Clique sur un matelot. | 👉 Click on a crew member. |
| 2 | MoveCrew | `Tutorial.MoveCrew` | 👉 Déplace ce matelot... | 👉 Move this crew member... |
| 3 | PickupPlank | `Tutorial.PickupPlank` | 👉 Prends des planches. | 👉 Pick up some planks. |
| 4 | RepairLeak | `Tutorial.RepairLeak` | 👉 Une fuite vient d'apparaître... | 👉 A leak has appeared... |
| 5 | PickupWater | `Tutorial.PickupWater` | 👉 Prends un seau d'eau. | 👉 Pick up a water bucket. |
| 6 | ExtinguishFire | `Tutorial.ExtinguishFire` | 👉 Un incendie vient d'apparaître... | 👉 A fire has appeared... |
| 7 | PickupCannonball | `Tutorial.PickupCannonball` | 👉 Prends un boulet de canon. | 👉 Pick up a cannonball. |
| 8 | FireCannon | `Tutorial.FireCannon` | 👉 Tire au canon... | 👉 Fire the cannon... |
| Final | FinalStep | `Tutorial.FinalStep` | 🎉 Fin du tutoriel... | 🎉 Tutorial complete... |

## 🐛 Dépannage

### Le texte ne se traduit pas

1. **Vérifier que la clé existe** dans le fichier CSV
2. **Vérifier l'orthographe** de la clé (respecter la casse)
3. **Vérifier que le fichier CSV est chargé** : le `LocalizationManager` doit avoir lu les fichiers
4. **Vérifier les logs** dans la Console Unity pour voir les erreurs

### Le texte affiche la clé au lieu de la traduction

- Cela signifie que la clé n'a pas été trouvée
- Vérifier que la clé existe dans le CSV avec la bonne orthographe
- Vérifier que la langue courante a une traduction pour cette clé

### Le texte ne se met pas à jour lors du changement de langue

- Vérifier que `LocalizationManager.OnLocalizationChanged` est bien déclenché
- Vérifier les logs pour voir si `OnLanguageChanged()` est appelé

## 📝 Notes Importantes

- **Priorité** : Si `localizationKey` est rempli, il est utilisé. Sinon, `instruction` est utilisé.
- **Fallback** : Si la clé n'existe pas, le système utilise automatiquement le texte dans `instruction`
- **Compatibilité** : Les tutoriels existants continuent de fonctionner avec le texte direct si aucune clé n'est définie
- **Performance** : Les traductions sont chargées une fois au démarrage, pas de surcharge en runtime

