# Guide d'intégration de l'IA ennemie

## 📋 État actuel du code

### ✅ Ce qui est déjà en place

1. **AiBoatComponent** (`Assets/_/Scripts/Fight/Components/AiBoatComponent.cs`)
   - ✅ Gère le tir automatique des canons
   - ❌ Ne gère PAS encore la maintenance automatique

2. **BoatComponent** (`Assets/_/Scripts/Fight/Components/BoatComponent.cs`)
   - ✅ A un champ `AiBoatComponent` (ligne 9)
   - ✅ Initialise correctement les TaskComponents et IncidentsComponents

3. **BoatsManager** (`Assets/_/Scripts/Managers/BoatsManager.cs`)
   - ✅ Initialise l'AiBoatComponent si présent (lignes 29-32)
   - ✅ Gère les zones et incidents

4. **Préfab BoatEnemyC**
   - ✅ A déjà un `AiBoatComponent` attaché (ligne 834 du prefab)
   - ✅ Paramètres configurés: ShootMinInterval=10, ShootMaxInterval=20

---

## 🔧 Ce qui doit être fait

### 1. Mettre à jour AiBoatComponent pour la maintenance

Le fichier actuel ne contient que la logique de tir. Il faut ajouter la logique de maintenance automatique.

**Fichier à modifier:** `Assets/_/Scripts/Fight/Components/AiBoatComponent.cs`

**Ce qui doit être ajouté:**
- Détection automatique des incidents actifs (feux, fuites)
- Assignation automatique de crews aux tâches de réparation
- Vérification périodique (toutes les 2 secondes)

### 2. Vérifier CrewsManager pour les crews ennemis

**Fichier:** `Assets/_/Scripts/Managers/CrewsManager.cs`

**Vérifications nécessaires:**
- ✅ Le préfab `CrewEnemyPrefab` doit être assigné dans l'inspecteur
- ✅ Le `EnemyCrewsParent` (Transform parent) doit être assigné
- ✅ La méthode `GetEnemyCrews()` doit exister pour retourner les crews ennemis

### 3. Configuration des préfabs de bateaux ennemis

**Préfabs concernés:**
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyA.prefab`
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyB.prefab`
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyC.prefab` ✅ (déjà configuré)
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyD.prefab`

**Pour chaque préfab, vérifier:**
1. Le GameObject racine a un composant `BoatComponent`
2. Le `BoatComponent` a un `AiBoatComponent` assigné dans le champ `Ai Boat Component`
3. Les `ZoneComponents` sont correctement assignés
4. Les `TaskComponents` (notamment les canons) sont présents dans les zones

### 4. Configuration dans la scène Battle

**Dans la scène `Assets/_/Scenes/Battle.unity`:**

1. **BoatsManager** (dans le GameManager ou SystemGameManager)
   - ✅ `Boat Component Player` doit être assigné
   - ⚠️ `Boat Component Enemy` doit être assigné (ou sera trouvé automatiquement)

2. **CrewsManager** (dans le GameManager ou SystemGameManager)
   - ✅ `Crews` (tableau des crews joueur) doit être assigné
   - ⚠️ `Crew Enemy Prefab` doit être assigné (préfab CrewEnemy)
   - ⚠️ `Enemy Crews Parent` doit être assigné (Transform où instancier les crews ennemis)

---

## 📝 Checklist d'intégration

### Étape 1: Code
- [ ] Mettre à jour `AiBoatComponent.cs` avec la logique de maintenance
- [ ] Vérifier que `CrewsManager.cs` a la méthode `GetEnemyCrews()`
- [ ] Vérifier que `CrewsManager.cs` instancie les crews ennemis

### Étape 2: Préfabs de bateaux ennemis
- [ ] BoatEnemyA: Vérifier `BoatComponent` + `AiBoatComponent`
- [ ] BoatEnemyB: Vérifier `BoatComponent` + `AiBoatComponent`
- [ ] BoatEnemyC: ✅ Déjà configuré
- [ ] BoatEnemyD: Vérifier `BoatComponent` + `AiBoatComponent`

### Étape 3: Scène Battle
- [ ] Assigner `Boat Component Enemy` dans `BoatsManager`
- [ ] Assigner `Crew Enemy Prefab` dans `CrewsManager`
- [ ] Assigner `Enemy Crews Parent` dans `CrewsManager`

### Étape 4: Test
- [ ] Lancer la scène Battle
- [ ] Vérifier que l'IA tire automatiquement
- [ ] Vérifier que l'IA répare les incidents automatiquement

---

## 🎯 Structure attendue dans les préfabs

```
BoatEnemyC (GameObject racine)
├── BoatComponent (composant)
│   ├── Zone Components: [Zone1, Zone2, Zone3, Zone4]
│   ├── Ai Boat Component: [AiBoatComponent] ← IMPORTANT
│   └── Mesh Renderers To Hide: [...]
├── Zone Part 1 (ZoneComponent)
│   ├── Task Components: [Canon1, Canon2, ...]
│   └── Incident Components: [Fire1, Leak1, ...]
├── Zone Part 2
├── Zone Part 3
└── Zone Part 4
```

---

## ⚙️ Paramètres de l'AiBoatComponent

Dans l'inspecteur Unity, pour chaque `AiBoatComponent`:

**Combat:**
- `Shoot Min Interval`: 6-10 secondes (temps min entre deux tirs)
- `Shoot Max Interval`: 16-20 secondes (temps max entre deux tirs)

**Maintenance (à ajouter):**
- `Maintenance Check Interval`: 2 secondes (fréquence de vérification)
- `Enable Maintenance AI`: true (activer/désactiver la maintenance)

---

## 🔍 Comment vérifier que tout fonctionne

1. **Tir automatique:**
   - Lancer la scène Battle
   - Observer que les canons ennemis tirent automatiquement toutes les 6-20 secondes

2. **Maintenance automatique:**
   - Créer un incident (feu ou fuite) sur le bateau ennemi
   - Observer qu'un crew ennemi se déplace automatiquement vers l'incident
   - Observer que le crew répare l'incident

---

## 🐛 Dépannage

**L'IA ne tire pas:**
- Vérifier que `AiBoatComponent` est assigné dans `BoatComponent`
- Vérifier que les `TaskCanonComponent` sont présents dans les zones
- Vérifier les logs Unity pour des erreurs

**L'IA ne répare pas:**
- Vérifier que `CrewEnemyPrefab` est assigné dans `CrewsManager`
- Vérifier que `EnemyCrewsParent` est assigné
- Vérifier que les crews ennemis sont bien instanciés (dans la hiérarchie)
- Vérifier que `EnableMaintenanceAI` est à `true`

**BoatComponentEnemy non trouvé:**
- Le code essaie de le trouver automatiquement
- Sinon, assigner manuellement dans `BoatsManager` dans la scène Battle

