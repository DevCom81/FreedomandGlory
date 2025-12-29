# Guide de Configuration de la Traduction - Disclaimer et Tutorial

Ce guide explique comment configurer les fichiers CSV pour que le Disclaimer et le Tutorial utilisent leurs fichiers respectifs.

## 📋 Vue d'ensemble

Le système SimpleLocalization charge **tous les fichiers CSV** définis dans `LocalizationSettings`. Les clés de tous les fichiers sont fusionnées dans un seul dictionnaire, donc vous pouvez utiliser des clés de n'importe quel fichier CSV.

## ✅ Configuration Actuelle

### Fichiers CSV existants :
- `Assets/Resources/Internationalization/Disclaimer.csv` - Pour le disclaimer bêta
- `Assets/Resources/Internationalization/Tutorial.csv` - Pour les étapes du tutoriel
- `Assets/Resources/Internationalization/General.csv` - Pour les textes généraux
- `Assets/Resources/Internationalization/Menu.csv` - Pour les menus

## 🔧 Étape 1 : Vérifier que les fichiers CSV sont dans LocalizationSettings

### 1.1 Ouvrir LocalizationSettings

1. Dans Unity, aller dans le menu : **Window → Simple Localization → Settings**
2. Ou trouver l'asset : `Assets/Binaries/SimpleLocalization/Resources/LocalizationSettings.asset`

### 1.2 Vérifier la liste des Sheets

Dans `LocalizationSettings`, vérifier que les fichiers suivants sont dans la liste **Sheets** :
- ✅ **Disclaimer** (avec TextAsset pointant vers `Disclaimer.csv`)
- ✅ **Tutorial** (avec TextAsset pointant vers `Tutorial.csv`)
- ✅ **General** (avec TextAsset pointant vers `General.csv`)
- ✅ **Menu** (avec TextAsset pointant vers `Menu.csv`)

### 1.3 Ajouter les fichiers manquants (si nécessaire)

Si un fichier n'est pas dans la liste :

1. Cliquer sur **"+"** pour ajouter un nouveau Sheet
2. **Name** : Entrer le nom (ex: `Disclaimer` ou `Tutorial`)
3. **Id** : Laisser à 0 (ou l'ID du Google Sheet si vous utilisez Google Sheets)
4. **Text Asset** : Glisser le fichier CSV correspondant depuis le Project
   - Pour Disclaimer : `Assets/Resources/Internationalization/Disclaimer.csv`
   - Pour Tutorial : `Assets/Resources/Internationalization/Tutorial.csv`

## 📝 Étape 2 : Vérifier le Format des Fichiers CSV

### 2.1 Format du fichier Disclaimer.csv

Le fichier doit avoir ce format :

```csv
Key,English,French
BetaDisclaimer_Text,"This game is a demo and beta, development is still ongoing.

Your feedback is super important to us! Join our Discord to share bugs and ideas.

For the Steam review, be lenient: we're still in development and improving the game thanks to you","Ce jeu est une démo et une bêta, le développement est toujours en cours.

Vos retours sont super importants pour nous ! Rejoignez notre Discord pour partager bugs et idées.

Pour la note Steam, soyez indulgents : on est encore en dev et on améliore le jeu grâce à vous"
```

**Points importants** :
- Première ligne : En-têtes avec `Key`, puis les langues (`English`, `French`, etc.)
- Les textes multi-lignes doivent être entre guillemets doubles `"`
- Les sauts de ligne dans les guillemets sont préservés

### 2.2 Format du fichier Tutorial.csv

Le fichier doit avoir ce format :

```csv
Key,English,French
Tutorial.Welcome,Bienvenue dans le tutoriel !,Welcome to the tutorial!
Tutorial.SelectCrew,👉 Clique gauche sur un matelot,👉 Use left click to select a sailor
Tutorial.MoveCrew,👉 Maintenant clique droit pour le faire bouger quelque part.,👉 Now use the right click to make him move somewhere.
Tutorial.PickupPlank,👉 Clique droit sur un tonneau de planches pour en prendre une.,👉 Right click on a plank barrel with a selected sailor to pick plank.
Tutorial.RepairLeak,👉 Le pont a été percé ! Tu peux le réparer avec une planche. Clique droit sur la fuite avec un matelot tenant une planche pour la réparer.,👉 The deck has been breached ! You can fix the leak with a plank. Right click on the leak with a sailor holding a plank to repair it.
Tutorial.PickupWater,👉 Maintenant prenons un sceau d'eau. Clique droit sur un tonneau d'eau pour remplir un sceau.,👉 Now let's pick up a water bucket. Right click on a water barrel to fill up a bucket.
Tutorial.ExtinguishFire,👉 Le bâteau prend feu ! Vite éteins le en cliquant droit dessus avec un matelot tenant un sceau d'eau.,👉 The ship caught fire ! Quick, extinguish it by right clicking on it with a sailor holding a water bucket.
Tutorial.PickupCannonball,👉 Maintenant c'est l'heure d'attaquer, dis à un matelot de prendre un boulet en cliquant droit sur un tonneau de boulets.,👉 Now it's time to attack, tell a sailor to pick up a cannonball by right clicking on a cannonball barrel.
Tutorial.FireCannon,👉 Parfait ! Maintenant clique droit sur un canon pour le charger et tirer.,👉 Great ! Now right click on a cannon to charge and fire it.
Tutorial.FinalStep,👉 Fin du tutoriel, à vous de jouer !,👉 Tutorial complete, have fun!
```

**Points importants** :
- Chaque ligne = une clé de traduction
- Format : `Clé,Anglais,Français`
- Pas de guillemets nécessaires pour les textes simples (une seule ligne)

## 🎮 Étape 3 : Vérifier les Clés dans les Scripts

### 3.1 BetaDisclaimer.cs

Le script `BetaDisclaimer.cs` utilise la clé : **`BetaDisclaimer_Text`**

Vérifier dans l'inspecteur du composant `BetaDisclaimer` :
- **Disclaimer Localization Key** : `BetaDisclaimer_Text`

Cette clé doit exister dans `Disclaimer.csv`.

### 3.2 TutorialManager.cs

Le script `TutorialManager.cs` utilise les clés avec le préfixe : **`Tutorial.`**

Pour chaque étape dans `TutorialManager` → `Steps` :
- **Localization Key** : Doit commencer par `Tutorial.` (ex: `Tutorial.SelectCrew`)

Ces clés doivent exister dans `Tutorial.csv`.

## ✅ Étape 4 : Tester

### 4.1 Tester le Disclaimer

1. Lancer la scène **MainMenu**
2. Vérifier que le disclaimer s'affiche avec le texte traduit
3. Changer la langue et vérifier que le texte se met à jour

### 4.2 Tester le Tutorial

1. Lancer la scène **Tutorial**
2. Vérifier que chaque étape affiche le texte traduit
3. Changer la langue et vérifier que les textes se mettent à jour

### 4.3 Vérifier les Logs

Dans la Console Unity, vous devriez voir :
- `[BetaDisclaimer] Using localized text with key 'BetaDisclaimer_Text'`
- `[TutorialManager] Using localized text for step 'SelectCrew' with key 'Tutorial.SelectCrew'`

Si vous voyez des warnings comme :
- `Localization key 'XXX' not found...`

Cela signifie que la clé n'existe pas dans les CSV ou n'est pas chargée.

## 🔄 Étape 5 : Recharger les Traductions (si nécessaire)

Si vous modifiez les fichiers CSV :

1. **Dans Unity Editor** : Les modifications sont automatiquement détectées
2. **Si les traductions ne se mettent pas à jour** :
   - Vérifier que `LocalizationManager.Read()` est appelé au démarrage
   - Vérifier que les fichiers CSV sont bien assignés dans `LocalizationSettings`
   - Redémarrer la scène

## 🐛 Dépannage

### Problème : Les traductions ne s'affichent pas

**Solutions** :
1. Vérifier que les fichiers CSV sont dans `LocalizationSettings` → `Sheets`
2. Vérifier que les `TextAsset` sont bien assignés pour chaque Sheet
3. Vérifier que `LocalizationManager.Read()` est appelé (normalement dans `InternationalizationManager.AwakeInitialize()`)
4. Vérifier les logs dans la Console Unity

### Problème : Les clés ne sont pas trouvées

**Solutions** :
1. Vérifier l'orthographe exacte de la clé (respecter la casse)
2. Vérifier que la clé existe dans le bon fichier CSV
3. Vérifier que le fichier CSV a le bon format (première ligne = en-têtes)
4. Vérifier qu'il n'y a pas d'espaces en trop dans les clés

### Problème : Les textes ne se mettent pas à jour lors du changement de langue

**Solutions** :
1. Vérifier que `LocalizationManager.OnLocalizationChanged` est bien déclenché
2. Vérifier que les scripts s'abonnent à cet événement :
   - `BetaDisclaimer` s'abonne dans `Awake()`
   - `TutorialManager` s'abonne dans `Awake()`

## 📋 Résumé

| Système | Fichier CSV | Clé de Localisation | Script |
|---------|-------------|---------------------|--------|
| Disclaimer | `Disclaimer.csv` | `BetaDisclaimer_Text` | `BetaDisclaimer.cs` |
| Tutorial | `Tutorial.csv` | `Tutorial.XXX` | `TutorialManager.cs` |

**Important** : Tous les fichiers CSV doivent être ajoutés dans `LocalizationSettings` → `Sheets` pour être chargés au démarrage.

