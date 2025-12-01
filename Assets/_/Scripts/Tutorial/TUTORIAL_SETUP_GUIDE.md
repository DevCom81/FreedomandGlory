# Guide de Configuration du Système de Tutoriel

## 📋 Vue d'ensemble

Ce système de tutoriel guide les joueurs à travers les bases du gameplay via 8 étapes interactives.

## 🎯 Étapes du Tutoriel

1. **SelectCrew** - Cliquer sur un matelot
2. **MoveCrew** - Déplacer le matelot
3. **PickupPlank** - Prendre des planches
4. **RepairLeak** - Réparer une fuite (créée automatiquement)
5. **PickupWater** - Prendre un seau d'eau
6. **ExtinguishFire** - Éteindre un incendie (créé automatiquement)
7. **PickupCannonball** - Prendre un boulet
8. **FireCannon** - Tirer au canon

## 🛠️ Configuration dans Unity

### Étape 1 : Créer le Prefab TutorialSystem

1. Créer un GameObject vide nommé `TutorialSystem`
2. Ajouter les composants suivants :
   - `TutorialManager`
   - `StepTriggers`
   - `TutorialIncidentHelper`

### Étape 2 : Configurer l'UI

1. Créer un Canvas (si pas déjà présent) :
   - Canvas → Render Mode: Screen Space - Overlay
   - Canvas Scaler → UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920x1080

2. Créer un Panel pour le fond :
   - Canvas → Panel (nommé `TutorialPanel`)
   - Image Component :
     - Color: Noir (0, 0, 0, 102) pour 40% transparence
     - Raycast Target: **DÉSACTIVÉ** (important pour permettre les clics à travers)
   - Ajouter un CanvasGroup component :
     - Blocks Raycasts: **DÉSACTIVÉ** (permet les clics à travers)
     - Interactable: **DÉSACTIVÉ**

3. Créer le texte d'instruction :
   - TutorialPanel → TextMeshPro - Text (nommé `InstructionText`)
   - Position: Centré
   - Font Size: 36
   - Alignment: Center
   - Color: Blanc
   - Text: "Bienvenue dans le tutoriel!"

4. Créer le Panel de fin de tutoriel :
   - Canvas → Panel (nommé `FinalStepPanel`)
   - Image Component :
     - Color: Noir (0, 0, 0, 200) pour 80% transparence
     - Raycast Target: **DÉSACTIVÉ**
   - CanvasGroup Component :
     - Blocks Raycasts: **DÉSACTIVÉ**
     - Interactable: **DÉSACTIVÉ**
   - **Désactiver ce panel par défaut** (dans l'inspecteur, décocher la case "Active")

5. Créer le texte de fin :
   - FinalStepPanel → TextMeshPro - Text (nommé `FinalStepText`)
   - Position: Centré (légèrement vers le haut)
   - Font Size: 48
   - Alignment: Center
   - Color: Blanc
   - Text: "🎉 Fin du tutoriel, à vous de jouer !"

6. Créer le bouton retour au menu :
   - FinalStepPanel → Button (nommé `ReturnToMenuButton`)
   - Position: Centré (légèrement vers le bas)
   - Text du bouton: "Retour au menu principal"
   - Style: Personnaliser selon votre design

### Étape 3 : Configurer TutorialManager

1. Assigner les références :
   - `Instruction Text`: Glisser le TextMeshPro `InstructionText` créé
   - `Tutorial Panel`: Glisser le Panel `TutorialPanel` créé
   - `Tutorial Canvas`: Glisser le Canvas
   - `Final Step Panel`: Glisser le Panel `FinalStepPanel` créé
   - `Final Step Text`: Glisser le TextMeshPro `FinalStepText` créé
   - `Return To Menu Button`: Glisser le Button `ReturnToMenuButton` créé

2. Configurer les Steps :
   - Dans l'inspecteur, cliquer sur "+" pour ajouter 8 steps
   - Pour chaque step, configurer :
     - `Step Name`: Nom unique (SelectCrew, MoveCrew, etc.)
     - `Instruction`: Texte affiché au joueur
     - `Highlight Target`: GameObject à mettre en évidence (optionnel)
     - `Highlight On Start`: Cocher si besoin

### Étape 4 : Configurer les Steps

#### Step 1 - SelectCrew
- Step Name: `SelectCrew`
- Instruction: `👉 Clique sur un matelot.`
- Highlight Target: (laisser vide ou assigner un matelot de référence)

#### Step 2 - MoveCrew
- Step Name: `MoveCrew`
- Instruction: `👉 Déplace ce matelot en cliquant à un autre endroit.`

#### Step 3 - PickupPlank
- Step Name: `PickupPlank`
- Instruction: `👉 Prends des planches.`
- Highlight Target: Assigner le GameObject TaskPickupPlank de la scène

#### Step 4 - RepairLeak
- Step Name: `RepairLeak`
- Instruction: `👉 Une fuite vient d'apparaître ! Clique dessus pour la réparer.`
- Highlight Target: (sera assigné automatiquement quand la fuite est créée)
- Dans `On Start` event: Ajouter un appel à `TutorialIncidentHelper.SpawnLeak()`

#### Step 5 - PickupWater
- Step Name: `PickupWater`
- Instruction: `👉 Prends un seau d'eau.`
- Highlight Target: Assigner le GameObject TaskPickupWater de la scène

#### Step 6 - ExtinguishFire
- Step Name: `ExtinguishFire`
- Instruction: `🔥 Un incendie vient de se déclarer. Clique dessus pour l'éteindre.`
- Highlight Target: (sera assigné automatiquement quand le feu est créé)
- Dans `On Start` event: Ajouter un appel à `TutorialIncidentHelper.SpawnFire()`

#### Step 7 - PickupCannonball
- Step Name: `PickupCannonball`
- Instruction: `👉 Prends un boulet.`
- Highlight Target: Assigner le GameObject TaskPickupCannonball de la scène

#### Step 8 - FireCannon
- Step Name: `FireCannon`
- Instruction: `👉 Charge le canon et tire !`
- Highlight Target: Assigner le GameObject TaskCanon de la scène

### Étape 5 : Configurer TutorialIncidentHelper

1. Assigner les Prefabs :
   - `Leak Prefab`: `Assets/_/Content/Prefabs/New Tasks System/Leak.prefab`
   - `Fire Prefab`: `Assets/_/Content/Prefabs/New Tasks System/Fire.prefab`

2. Configurer les positions de spawn :
   - `Leak Spawn Position`: Position relative où créer la fuite
   - `Fire Spawn Position`: Position relative où créer le feu
   - `Spawn Parent`: Transform parent (généralement le bateau du joueur)

### Étape 6 : Configurer les Events Unity

Pour les steps 4 et 6, configurer les UnityEvents :

1. **Step 4 - RepairLeak** :
   - Dans `On Start` → `+` → Glisser `TutorialIncidentHelper`
   - Sélectionner `TutorialIncidentHelper.SpawnLeak()`

2. **Step 6 - ExtinguishFire** :
   - Dans `On Start` → `+` → Glisser `TutorialIncidentHelper`
   - Sélectionner `TutorialIncidentHelper.SpawnFire()`

### Étape 7 : Ajouter dans la Scène

1. Glisser le prefab `TutorialSystem` dans la scène TestScene
2. Vérifier que tous les GameObjects référencés existent dans la scène :
   - TaskPickupPlank
   - TaskPickupWater
   - TaskPickupCannonball
   - TaskCanon

## ✅ Vérifications Finales

- [ ] TutorialManager a toutes les références assignées
- [ ] Les 8 steps sont configurées avec les bons noms
- [ ] Les highlight targets sont assignés pour les steps 3, 5, 7, 8
- [ ] TutorialIncidentHelper a les prefabs assignés
- [ ] Les events Unity sont configurés pour spawner les incidents
- [ ] Le prefab est dans la scène TestScene
- [ ] **Le Panel a Raycast Target DÉSACTIVÉ** (pour permettre les clics à travers)
- [ ] **Le CanvasGroup a Blocks Raycasts DÉSACTIVÉ** (pour permettre les clics à travers)

## 🐛 Debug

Le système logge toutes les actions importantes dans la Console Unity :
- Démarrage du tutoriel
- Changement de step
- Validation de step
- Fin du tutoriel

Utilisez ces logs pour déboguer si nécessaire.

## 🔧 Dépannage

### Problème : Impossible de cliquer à travers le Canvas

**Symptôme** : Les clics ne passent pas à travers le Panel du tutoriel.

**Solution** :
1. Sélectionner le `TutorialPanel` dans la hiérarchie
2. Dans l'Image Component, **décocher "Raycast Target"**
3. Si un CanvasGroup existe, vérifier que **"Blocks Raycasts" est décoché**
4. Si le problème persiste, le TutorialManager configure automatiquement cela au démarrage, mais vous pouvez aussi le faire manuellement :
   - Ajouter un CanvasGroup au Panel
   - Décocher "Blocks Raycasts"
   - Décocher "Interactable"

**Note** : Le TutorialManager configure automatiquement ces paramètres au démarrage du tutoriel, mais il est recommandé de les configurer manuellement dans le prefab pour éviter tout problème.

## 📝 Notes

- Le système bloque automatiquement les actions non autorisées pendant le tutoriel
- Les highlights sont automatiquement désactivés entre les steps
- Le panel UI disparaît automatiquement à la fin du tutoriel


