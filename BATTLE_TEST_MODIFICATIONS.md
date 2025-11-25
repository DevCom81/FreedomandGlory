# Modifications pour BattleTest.Unity

## GUIDs des Préfabs

### Bateaux
- **New Boat (Ship Player)**: `0aad67f0eba96b8408a4a93554741080`
- Chemin: `Assets/_/Content/Prefabs/Boats/New Boats/Ship Player.prefab`

### Crews (New Crew)
- **JavierPrefab**: `25f797695df727c46be7a86fb8b4f744`
- **ValkaPrefab**: `d0f47fca9ff130045b4ecb8b013192f9`
- **MatelotPrefab**: `807ae467dcac5e349aff86e078bcc990`
- Chemin: `Assets/_/Content/Prefabs/NewCrew/`

### UI
- **Player HUD**: `a124dd1b08ca4cb4b9d6f6a58a3c9a19`
- Chemin: `Assets/_/Content/Prefabs/UI/Player HUD.prefab`

### Incidents
- **FireIncident**: `3ae2f4521cc5891428b0092591921f8a`
- **HoleIncident (Leak)**: `8466f1eceb252594e88ed3f03f90e003`
- Chemin: `Assets/_/Content/Prefabs/Incident/`

### Barrels (Generators)
- **WaterBarrelGenerator**: `7f62aa655723af64399b6d7dffc95315`
- **PlankBarrelGenerator**: `28a19f4d90c9d554ba9823a7d7d591fc`
- **CannonballBarrelGenerator**: `7b4083ccebf78c24abba948cbd93a33f`
- Chemin: `Assets/_/Content/Prefabs/ResourcePlacement/Generator/`

## Instructions de Configuration

### 1. Managers (Déjà présents - Vérifier)
- ✅ ResourceManager - Configuré
- ✅ SelectionAIManager - Configuré avec selectionCirclePrefab
- ✅ BoatStateManager - Configuré
- ✅ CameraManager - Configuré avec Camera assignée
- ⚠️ CrewsManager - Présent mais Crews array est vide

### 2. Ajouter Player HUD
- Ajouter une instance du préfab "Player HUD" dans la scène
- S'assurer qu'il est enfant d'un Canvas existant ou créer un Canvas

### 3. Remplacer le Bateau du Joueur
- Trouver l'instance du bateau actuel dans la scène
- La remplacer par "Ship Player.prefab" (GUID: 0aad67f0eba96b8408a4a93554741080)
- Conserver la position et rotation actuelles

### 4. Configurer CrewsManager avec CrewSlots
- Créer des GameObject CrewSlot dans la scène
- Assigner les préfabs New Crew (JavierPrefab, ValkaPrefab, MatelotPrefab) aux CrewSlots
- Assigner les CrewComponents des CrewSlots au tableau Crews du CrewsManager

### 5. Ajouter Incidents et Barrels
- Ajouter des instances de FireIncident.prefab dans la scène
- Ajouter des instances de HoleIncident.prefab (Leak) dans la scène
- Ajouter des instances des BarrelGenerators (Water, Plank, Cannonball) dans la scène

