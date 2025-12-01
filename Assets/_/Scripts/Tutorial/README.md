# Système de Tutoriel - Documentation

## 📦 Fichiers Créés

### Scripts Principaux
- **TutorialManager.cs** - Gestionnaire principal du tutoriel avec système de steps
- **StepTriggers.cs** - Triggers pour valider les étapes du tutoriel
- **HighlightTarget.cs** - Composant pour mettre en évidence les objets interactifs
- **TutorialIncidentHelper.cs** - Helper pour créer automatiquement les incidents (fuites/feux)

### Documentation
- **TUTORIAL_SETUP_GUIDE.md** - Guide complet de configuration dans Unity
- **README.md** - Ce fichier

## 🔧 Modifications Apportées aux Scripts Existants

Les scripts suivants ont été modifiés pour intégrer les triggers du tutoriel :

1. **SelectionAIManager.cs** - Ajout du trigger `OnCrewSelected()`
2. **AIController.cs** - Ajouts des triggers :
   - `OnCrewMoved()` - Quand un matelot se déplace
   - `OnPlankPicked()` - Quand une planche est prise
   - `OnWaterBucketPicked()` - Quand un seau d'eau est pris
   - `OnCannonballPicked()` - Quand un boulet est pris
3. **Leak.cs** - Ajout du trigger `OnLeakRepaired()` quand une fuite est réparée
4. **Fire.cs** - Ajout du trigger `OnFireExtinguished()` quand un feu est éteint
5. **Cannon.cs** - Ajout du trigger `OnCannonFired()` quand un canon tire

## ✅ Fonctionnalités

### Système de Steps
- 8 étapes guidées couvrant toutes les bases du gameplay
- Validation automatique via triggers
- Transitions automatiques entre les étapes

### Highlights
- Mise en évidence automatique des objets interactifs
- Support pour objets créés dynamiquement (fuites/feux)
- Désactivation automatique entre les étapes

### Gestion des Incidents
- Création automatique de fuites et feux pendant le tutoriel
- Positionnement configurable
- Nettoyage automatique

### UI
- Panel semi-transparent avec instructions
- Texte centré et lisible
- Disparition automatique à la fin

### Blocage d'Actions
- Le système bloque automatiquement les actions non autorisées
- Seules les actions attendues sont permises à chaque étape

## 🚀 Utilisation Rapide

1. **Créer le Prefab** :
   - Créer un GameObject `TutorialSystem`
   - Ajouter les composants : `TutorialManager`, `StepTriggers`, `TutorialIncidentHelper`

2. **Configurer l'UI** :
   - Créer un Canvas avec Panel et TextMeshPro
   - Assigner les références dans TutorialManager

3. **Configurer les Steps** :
   - Ajouter 8 steps dans TutorialManager
   - Configurer les noms, instructions et highlight targets
   - Configurer les UnityEvents pour spawner les incidents

4. **Ajouter dans la Scène** :
   - Glisser le prefab dans TestScene
   - Vérifier que tous les GameObjects référencés existent

Voir **TUTORIAL_SETUP_GUIDE.md** pour les détails complets.

## 🎯 Étapes du Tutoriel

1. **SelectCrew** - Sélectionner un matelot
2. **MoveCrew** - Déplacer le matelot
3. **PickupPlank** - Prendre des planches
4. **RepairLeak** - Réparer une fuite (créée automatiquement)
5. **PickupWater** - Prendre un seau d'eau
6. **ExtinguishFire** - Éteindre un incendie (créé automatiquement)
7. **PickupCannonball** - Prendre un boulet
8. **FireCannon** - Tirer au canon

## 🐛 Debug

Tous les événements importants sont loggés dans la Console Unity :
- `[TutorialManager]` - Gestion des steps
- `[StepTriggers]` - Validation des triggers
- `[TutorialIncidentHelper]` - Création d'incidents
- `[HighlightTarget]` - Gestion des highlights

## 📝 Notes Importantes

- Le système ne modifie PAS le gameplay existant, seulement ajoute des hooks
- Les triggers sont optionnels (vérifient si StepTriggers.Instance existe)
- Le tutoriel peut être skippé via `TutorialManager.Instance.SkipTutorial()`
- Le système est compatible avec le gameplay existant

## 🔄 Intégration Future

Pour ajouter de nouvelles étapes :
1. Ajouter une nouvelle step dans TutorialManager
2. Créer une méthode dans StepTriggers
3. Appeler la méthode depuis le script approprié
4. Configurer le highlight target si nécessaire


