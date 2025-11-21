# Analyse du Système de Tâches et Alignement de TaskPump

## 📋 Analyse du Système Actuel

### 1. **Tâches PickUp** (Ramasser des ressources)
- **PickUpPlank** : Ramasser une planche
- **PickUpBucket** : Prendre un seau d'eau
- **PickUpRoundShoot** : Ramasser un boulet

**Schéma de fonctionnement :**
```
OnInterractTask() → Task.StartTask() → Timer démarre
↓
BoatsManager.OnTimeUpdated() → task.ProgressTask(deltaTime) → Timer progresse
↓
TaskPerformed() = true → Task.ProgressTask() gère :
  - Boat.TryConsumeResource(Loot, 1) puis Second.SetResource(Loot)
  - TaskCompleted event déclenché
```

**Configuration TaskData :**
- `Requirement` : null (pas besoin de ressource en main)
- `Loot` : la ressource à récupérer (Plank, Bucket, RoundShoot)

### 2. **Extinguish** (Éteindre un incendie)

**Schéma de fonctionnement :**
```
OnInterractTask() → Task.StartTask() → Timer démarre
↓
BoatsManager.OnTimeUpdated() → task.ProgressTask(deltaTime) → Timer progresse
↓
TaskPerformed() = true → Task.ProgressTask() gère :
  - Second.UseResource() (consomme le seau)
  - Incident.DecreaseIntensity() (réduit l'intensité de l'incendie)
  - TaskCompleted event déclenché
```

**Configuration TaskData :**
- `Requirement` : WaterBucket (besoin d'un seau d'eau en main)
- `Loot` : null

### 3. **RepairHole** (Réparer une fuite)

**Schéma de fonctionnement :**
```
OnInterractTask() → Task.StartTask() → Timer démarre
↓
BoatsManager.OnTimeUpdated() → task.ProgressTask(deltaTime) → Timer progresse
↓
TaskPerformed() = true → Task.ProgressTask() gère :
  - Second.UseResource() (consomme la planche)
  - Incident.DecreaseIntensity() (réduit l'intensité de la fuite)
  - TaskCompleted event déclenché
```

**Configuration TaskData :**
- `Requirement` : Plank (besoin d'une planche en main)
- `Loot` : null

### 4. **PumpWater** (Pomper l'eau) - AVANT MODIFICATION

**Ancien schéma (non aligné) :**
```
OnInterractTask() → Task.StartTask() + réduction immédiate de 10 points d'inondation
↓
BoatsManager.OnTimeUpdated() → task.ProgressTask(deltaTime) → Timer progresse
↓
TaskPerformed() = true → Task.ProgressTask() gère :
  - TaskCompleted event déclenché (mais rien ne se passe pour l'inondation)
```

**Problème :** La réduction d'inondation se faisait dans `OnInterractTask()` au lieu de `TaskCompleted`, ce qui n'était pas aligné avec les autres tâches.

## ✅ Solution : Alignement de TaskPump

### Nouveau Schéma de TaskPump (ALIGNÉ)

**Schéma de fonctionnement :**
```
OnInterractTask() → Task.StartTask() → Timer démarre
↓
BoatsManager.OnTimeUpdated() → task.ProgressTask(deltaTime) → Timer progresse
↓
TaskPerformed() = true → Task.ProgressTask() gère :
  - TaskCompleted event déclenché
  - OnPumpTaskCompleted() appelé → Boat.DecreaseFloodPoints(10f)
```

**Configuration TaskData :**
- `Requirement` : null (pas besoin de ressource en main)
- `Loot` : null

### Modifications Apportées

1. **Déplacement de la logique de réduction d'inondation**
   - **Avant** : Réduction dans `OnInterractTask()` (immédiate à l'entrée dans le trigger)
   - **Après** : Réduction dans `OnPumpTaskCompleted()` (quand la tâche est complétée)

2. **Utilisation de `Task.Boat` au lieu de `SystemGameManager.GameState.BoatPlayer`**
   - Fonctionne automatiquement pour les deux bateaux (joueur et ennemi)
   - `Task.Boat` est correctement initialisé lors de la création de la tâche via `Zone.AddTask()`

3. **Abonnement à `TaskCompleted` dans `Initialize()`**
   - Si la tâche est une TaskPump, on s'abonne à `TaskCompleted`
   - La méthode `OnPumpTaskCompleted()` est appelée automatiquement quand la tâche est complétée

### Code Modifié

**Fichier :** `Assets/_/Scripts/Fight/Components/TaskComponent.cs`

**Changements principaux :**
- Ajout de l'abonnement à `TaskCompleted` pour TaskPump dans `Initialize()`
- Création de la méthode `OnPumpTaskCompleted()` qui réduit l'inondation
- Suppression de la logique de réduction d'inondation dans `OnInterractTask()`
- Suppression du flag `_hasReducedFloodForThisInteraction` (plus nécessaire)

## 🔄 Comparaison avec les Autres Tâches

| Tâche | Effet sur le Bateau | Moment de l'effet | Méthode utilisée |
|-------|---------------------|-------------------|------------------|
| **Extinguish** | Réduit l'intensité de l'incendie | `TaskCompleted` | `Incident.DecreaseIntensity()` |
| **RepairHole** | Réduit l'intensité de la fuite | `TaskCompleted` | `Incident.DecreaseIntensity()` |
| **PumpWater** | Réduit l'inondation | `TaskCompleted` | `Boat.DecreaseFloodPoints()` |

Toutes les tâches suivent maintenant le même schéma : l'effet se produit dans `TaskCompleted`, après la progression complète du timer.

## 🤖 Compatibilité avec l'IA Ennemie

L'IA ennemie (`AiBoatComponent`) utilise `TaskComponent` de manière générique :
- Elle assigne des crews aux tâches via `TaskComponent`
- Elle utilise `Task.StartTask()` et laisse le système gérer la progression
- Elle n'a pas besoin de connaître les détails spécifiques de chaque tâche

**Résultat :** La modification est **100% compatible** avec l'IA ennemie car :
1. L'IA ennemie utilise `TaskComponent` de manière générique
2. La réduction d'inondation se fait automatiquement via `TaskCompleted`
3. `Task.Boat` est correctement défini pour les deux bateaux

## 📝 Résumé des Avantages

1. ✅ **Alignement** : TaskPump suit maintenant le même schéma que les autres tâches
2. ✅ **Cohérence** : Toutes les modifications d'état du bateau se font dans `TaskCompleted`
3. ✅ **Compatibilité** : Fonctionne pour les deux bateaux (joueur et ennemi)
4. ✅ **IA Ennemie** : Compatible sans modification supplémentaire
5. ✅ **Maintenabilité** : Code plus simple et plus facile à comprendre

## 🎯 Points d'Attention

- La réduction d'inondation se fait maintenant **uniquement quand la tâche est complétée**, pas immédiatement à l'entrée dans le trigger
- Cela signifie que le crew doit attendre la fin du timer pour que l'inondation soit réduite
- C'est cohérent avec les autres tâches (Extinguish, RepairHole) qui nécessitent aussi la complétion de la tâche

