# Guide visuel détaillé : Assignations Unity

## 🎯 Structure de la scène Battle

Dans la scène Battle, vous devriez avoir une structure comme ceci :

```
Hiérarchie Battle.unity
│
├── GameManager (GameObject principal)
│   ├── SystemGameManager (composant)
│   ├── Main (composant)
│   │
│   ├── InputManager (GameObject enfant)
│   │   └── InputsManager (composant)
│   │
│   ├── CrewsManager (GameObject enfant) ← ICI pour assignations
│   │   └── CrewsManager (composant)
│   │
│   ├── BoatsManager (GameObject enfant) ← ICI pour assignations
│   │   └── BoatsManager (composant)
│   │
│   └── ... (autres managers)
│
├── BoatEnemyC (ou autre nom de bateau ennemi) ← ICI pour assignation
│   └── BoatComponent (composant)
│
└── ... (autres objets de la scène)
```

---

## 📍 ÉTAPE 1 : Localiser les Managers

### Option A : Si GameManager est un préfab instancié

1. Dans la **Hiérarchie**, chercher **`GameManager`**
2. **Cliquer** dessus pour le sélectionner
3. Dans l'**Inspecteur**, vous verrez le composant `SystemGameManager`
4. **Déplier** le champ `Managers` (Array)
5. Vous verrez une liste de managers, chercher :
   - Un GameObject avec `BoatsManager` (composant)
   - Un GameObject avec `CrewsManager` (composant)

### Option B : Si les Managers sont des enfants directs

1. Dans la **Hiérarchie**, chercher **`GameManager`**
2. **Déplier** le GameObject (flèche ▶ devient ▼)
3. Chercher les enfants :
   - **`BoatsManager`** (GameObject)
   - **`CrewsManager`** (GameObject)

### Option C : Recherche rapide

1. Dans la barre de recherche de la **Hiérarchie**, taper : **`BoatsManager`**
2. **Double-cliquer** sur le résultat pour le sélectionner
3. Répéter pour **`CrewsManager`**

---

## 🚢 ÉTAPE 2 : Assigner "Boat Component Enemy" dans BoatsManager

### 2.1 Sélectionner BoatsManager

1. **Sélectionner** le GameObject **`BoatsManager`** dans la Hiérarchie
2. Dans l'**Inspecteur**, vous devriez voir :

```
BoatsManager (Script)
├── Boat Component Player: [BoatPlayerC (BoatComponent)]
└── Boat Component Enemy: None (Boat Component) ← VIDE, À ASSIGNER
```

### 2.2 Trouver le bateau ennemi

**Méthode 1 : Le bateau est déjà dans la scène**

1. Dans la **Hiérarchie**, chercher un GameObject avec "Enemy" dans le nom
2. Exemples possibles :
   - `BoatEnemyC`
   - `BoatEnemyA`
   - `BoatEnemyB`
   - `BoatEnemyD`
   - Ou simplement un GameObject qui représente le bateau ennemi

3. **Cliquer** sur ce GameObject pour le sélectionner

4. Dans l'**Inspecteur**, vérifier qu'il a un composant **`Boat Component`**
   - Si oui : ✅ Parfait, continuez
   - Si non : ❌ Ce n'est pas le bon GameObject, chercher ailleurs

**Méthode 2 : Le bateau n'est pas dans la scène**

1. Dans le **Project**, aller vers :
   ```
   Assets/_/Content/Prefabs/Boats/BoatsEnemy/
   ```

2. **Faire glisser** le préfab (ex: `BoatEnemyC.prefab`) dans la **Hiérarchie**

3. Le préfab est maintenant instancié dans la scène

4. **Sélectionner** cette instance dans la Hiérarchie

### 2.3 Faire l'assignation - Méthode Drag & Drop

**Instructions pas à pas :**

1. **Sélectionner** le GameObject du bateau ennemi dans la **Hiérarchie**
   - Exemple : `BoatEnemyC`

2. **Maintenir le bouton gauche de la souris** enfoncé sur ce GameObject

3. **Faire glisser** la souris vers l'**Inspecteur** (panneau de droite)

4. **Survoler** le champ `Boat Component Enemy` dans le composant `BoatsManager`

5. Le champ devrait se **surligner** en bleu

6. **Relâcher** le bouton de la souris

7. ✅ Le champ devrait maintenant afficher : `BoatEnemyC (BoatComponent)`

**Si ça ne fonctionne pas :**

- Vérifier que vous avez bien sélectionné le GameObject du bateau (pas un enfant)
- Vérifier que le GameObject a bien un composant `Boat Component`
- Essayer la méthode alternative ci-dessous

### 2.4 Méthode alternative : Sélecteur d'objets

1. Dans l'**Inspecteur**, avec `BoatsManager` visible
2. **Cliquer** sur le **petit cercle** (⭕) à droite du champ `Boat Component Enemy`
3. Une fenêtre **"Select BoatComponent"** s'ouvre
4. Dans cette fenêtre :
   - Si le bateau est dans la scène : il apparaîtra dans la liste "Scene"
   - **Double-cliquer** sur le GameObject du bateau ennemi
5. Le champ est maintenant assigné

### 2.5 Vérification

Après l'assignation, le champ devrait ressembler à :

```
Boat Component Enemy: BoatEnemyC (BoatComponent) ✅
```

**Au lieu de :**

```
Boat Component Enemy: None (Boat Component) ❌
```

---

## 👥 ÉTAPE 3 : Assigner "Crew Enemy Prefab" dans CrewsManager

### 3.1 Sélectionner CrewsManager

1. **Sélectionner** le GameObject **`CrewsManager`** dans la Hiérarchie
2. Dans l'**Inspecteur**, vous devriez voir :

```
CrewsManager (Script)
├── Crews: [Array avec des crews joueur]
├── Crew Enemy Prefab: None (Game Object) ← VIDE, À ASSIGNER
└── Enemy Crews Parent: None (Transform) ← VIDE, À ASSIGNER (étape suivante)
```

### 3.2 Localiser le préfab CrewEnemy

1. Dans le **Project** (panneau en bas de l'écran), naviguer vers :
   ```
   Assets
   └── _/
       └── Content/
           └── Prefabs/
               └── Crews/
   ```

2. Chercher le fichier : **`CrewEnemy.prefab`**

3. **Vérifier** que le fichier existe :
   - ✅ Si oui : continuez
   - ❌ Si non : voir la section "Dépannage" à la fin

### 3.3 Faire l'assignation - Drag & Drop depuis Project

**Instructions pas à pas :**

1. Dans le **Project**, **cliquer** sur **`CrewEnemy.prefab`**
   - Le fichier est maintenant sélectionné (surbrillance bleue)

2. **Maintenir le bouton gauche de la souris** enfoncé sur ce préfab

3. **Faire glisser** la souris vers l'**Inspecteur** (panneau de droite)

4. **Survoler** le champ `Crew Enemy Prefab` dans le composant `CrewsManager`

5. Le champ devrait se **surligner** en bleu

6. **Relâcher** le bouton de la souris

7. ✅ Le champ devrait maintenant afficher : `CrewEnemy (GameObject)`

**Note importante :**
- Vous glissez depuis le **Project** (pas depuis la Hiérarchie)
- C'est un **préfab** (fichier .prefab), pas une instance dans la scène

### 3.4 Méthode alternative : Sélecteur d'objets

1. Dans l'**Inspecteur**, **cliquer** sur le **petit cercle** (⭕) à droite du champ
2. Une fenêtre s'ouvre avec deux onglets : **"Assets"** et **"Scene"**
3. Cliquer sur l'onglet **"Assets"**
4. Naviguer vers : `Assets/_/Content/Prefabs/Crews/`
5. **Double-cliquer** sur `CrewEnemy.prefab`
6. Le champ est maintenant assigné

### 3.5 Vérification

Le champ devrait maintenant afficher :

```
Crew Enemy Prefab: CrewEnemy (GameObject) ✅
```

---

## 📁 ÉTAPE 4 : Assigner "Enemy Crews Parent" dans CrewsManager

### 4.1 Comprendre ce qu'on crée

`Enemy Crews Parent` est un **GameObject vide** qui servira de **dossier parent** pour organiser les crews ennemis dans la hiérarchie.

**Exemple de ce qui se passera :**
```
Avant (sans parent) :
├── CrewEnemy(Clone)
├── CrewEnemy(Clone)
└── CrewEnemy(Clone)

Après (avec parent) :
└── EnemyCrews (parent)
    ├── CrewEnemy(Clone)
    ├── CrewEnemy(Clone)
    └── CrewEnemy(Clone)
```

### 4.2 Créer le GameObject parent

**Option recommandée : Créer comme enfant du bateau ennemi**

1. Dans la **Hiérarchie**, **sélectionner** le GameObject du bateau ennemi
   - Exemple : `BoatEnemyC`

2. **Clic droit** sur ce GameObject

3. Dans le menu contextuel, choisir :
   - **`Create Empty`** (anglais)
   - Ou **`Créer > Créer un objet vide`** (français)

4. Un nouveau GameObject apparaît comme **enfant** du bateau ennemi

5. **Renommer** ce GameObject :
   - **Clic droit** sur le nouveau GameObject
   - Choisir **`Rename`** (ou appuyer sur **F2**)
   - Taper : **`EnemyCrews`**
   - Appuyer sur **Entrée**

**Option alternative : Créer à la racine de la scène**

1. Dans la **Hiérarchie**, **clic droit** dans un espace vide (pas sur un GameObject)

2. Choisir **`Create Empty`**

3. **Renommer** : **`EnemyCrews`**

4. Ce GameObject sera à la racine de la scène

### 4.3 Faire l'assignation

1. Dans l'**Inspecteur**, avec le `CrewsManager` visible

2. **Faire glisser** le GameObject **`EnemyCrews`** (de la Hiérarchie) vers le champ `Enemy Crews Parent`

3. **Relâcher** le clic

4. ✅ Le champ devrait maintenant afficher : `EnemyCrews (Transform)`

### 4.4 Vérification

Le champ devrait maintenant afficher :

```
Enemy Crews Parent: EnemyCrews (Transform) ✅
```

---

## ✅ VÉRIFICATION FINALE

### Checklist complète

Vérifier que tous les champs sont assignés :

**Dans BoatsManager :**
- [ ] `Boat Component Player` : ✅ Assigné (ex: BoatPlayerC)
- [ ] `Boat Component Enemy` : ✅ Assigné (ex: BoatEnemyC)

**Dans CrewsManager :**
- [ ] `Crews` : ✅ Array avec des crews (ex: [Crew1, Crew2])
- [ ] `Crew Enemy Prefab` : ✅ Assigné (ex: CrewEnemy)
- [ ] `Enemy Crews Parent` : ✅ Assigné (ex: EnemyCrews)

### Sauvegarder

1. **Menu** : `File > Save` (ou **Ctrl+S** / **Cmd+S**)
2. Ou **clic droit** sur la scène dans le Project > `Save`

### Test

1. **Lancer** la scène en mode Play (bouton ▶ en haut)
2. **Observer** la Hiérarchie :
   - Les crews ennemis devraient apparaître sous `EnemyCrews`
3. **Observer** le jeu :
   - Les canons ennemis devraient tirer automatiquement
4. **Vérifier** la Console (panneau en bas) :
   - Ne devrait pas y avoir d'erreurs rouges

---

## 🆘 DÉPANNAGE DÉTAILLÉ

### Problème : Je ne trouve pas le GameManager

**Solutions :**

1. **Recherche dans la Hiérarchie :**
   - Barre de recherche : taper `GameManager`
   - Ou taper `SystemGameManager`

2. **Vérifier si c'est un préfab :**
   - Chercher dans le Project : `Assets/_/Content/Prefabs/GameManager.prefab`
   - Si c'est un préfab, il devrait être instancié dans la scène

3. **Vérifier la structure :**
   - Le GameManager pourrait être à la racine de la Hiérarchie
   - Ou dans un dossier "Managers"

### Problème : Le drag & drop ne fonctionne pas

**Causes possibles :**

1. **Mauvais type d'objet :**
   - Pour `Boat Component Enemy` : glisser un GameObject avec `BoatComponent`
   - Pour `Crew Enemy Prefab` : glisser un préfab depuis le Project
   - Pour `Enemy Crews Parent` : glisser n'importe quel GameObject

2. **Mauvais panneau :**
   - `Boat Component Enemy` : glisser depuis la **Hiérarchie**
   - `Crew Enemy Prefab` : glisser depuis le **Project**
   - `Enemy Crews Parent` : glisser depuis la **Hiérarchie**

3. **Solution alternative :**
   - Utiliser le sélecteur d'objets (petit cercle ⭕) à la place

### Problème : Le champ reste "None" après assignation

**Solutions :**

1. **Vérifier le type :**
   - `Boat Component Enemy` attend un `BoatComponent`, pas un GameObject
   - Si vous glissez un GameObject, Unity devrait trouver automatiquement le composant
   - Sinon, utiliser le sélecteur d'objets

2. **Vérifier que l'objet est valide :**
   - Le GameObject doit être actif (coche ✓ dans la Hiérarchie)
   - Le composant doit être présent et activé

3. **Réessayer :**
   - Désélectionner et resélectionner le GameObject
   - Réessayer le drag & drop

### Problème : Je ne trouve pas CrewEnemy.prefab

**Solutions :**

1. **Vérifier le chemin exact :**
   ```
   Assets/_/Content/Prefabs/Crews/CrewEnemy.prefab
   ```

2. **Si le préfab n'existe pas :**
   - Option A : Créer un nouveau préfab basé sur un crew existant
   - Option B : Utiliser temporairement un autre préfab de crew
   - Option C : Demander où se trouve le préfab CrewEnemy

3. **Vérifier les filtres :**
   - Dans le Project, vérifier que les filtres ne masquent pas les préfabs
   - Bouton de filtre en haut du Project : s'assurer que "Prefabs" est coché

### Problème : Les crews ennemis ne s'instancient pas

**Vérifications :**

1. **Crew Enemy Prefab assigné ?**
   - Vérifier dans l'Inspecteur que le champ n'est pas "None"

2. **Enemy Crews Parent assigné ?**
   - Vérifier dans l'Inspecteur que le champ n'est pas "None"

3. **Console Unity :**
   - Ouvrir la Console (menu : `Window > General > Console`)
   - Chercher des erreurs ou warnings en rouge/jaune
   - Lire les messages pour comprendre le problème

4. **Vérifier le GameState :**
   - Le `BoatEnnemy` doit avoir des `Seconds` définis
   - Vérifier dans le `SystemGameManager` > `GameData`

---

## 📸 Exemple de structure finale

```
Hiérarchie Battle.unity (après assignations)
│
├── GameManager
│   ├── SystemGameManager (composant)
│   │   └── Managers: [BoatsManager, CrewsManager, ...]
│   │
│   ├── BoatsManager (GameObject)
│   │   └── BoatsManager (composant)
│   │       ├── Boat Component Player: [BoatPlayerC] ✅
│   │       └── Boat Component Enemy: [BoatEnemyC] ✅
│   │
│   └── CrewsManager (GameObject)
│       └── CrewsManager (composant)
│           ├── Crews: [Crew1, Crew2, ...] ✅
│           ├── Crew Enemy Prefab: [CrewEnemy] ✅
│           └── Enemy Crews Parent: [EnemyCrews] ✅
│
├── BoatEnemyC
│   ├── BoatComponent (composant)
│   │   ├── Zone Components: [...]
│   │   └── Ai Boat Component: [AiBoatComponent] ✅
│   ├── Zone Part 1
│   ├── Zone Part 2
│   ├── Zone Part 3
│   ├── Zone Part 4
│   └── EnemyCrews ← Parent créé manuellement
│       ├── CrewEnemy(Clone) ← Instancié automatiquement au runtime
│       └── CrewEnemy(Clone) ← Instancié automatiquement au runtime
│
└── ... (autres objets)
```

---

## 💡 Astuces supplémentaires

### Astuce 1 : Utiliser les raccourcis clavier

- **F2** : Renommer un GameObject sélectionné
- **Ctrl+D** : Dupliquer un GameObject
- **Ctrl+S** : Sauvegarder la scène
- **F** : Focus sur un GameObject sélectionné (dans la vue Scene)

### Astuce 2 : Organiser la hiérarchie

- Créer des dossiers vides (GameObjects vides) pour organiser
- Exemple : Créer "=== Boats ===" et "=== Managers ===" comme parents

### Astuce 3 : Vérifier les assignations

- Si un champ est assigné, il affiche le nom de l'objet
- Si un champ est vide, il affiche "None (Type)"
- Les champs assignés ont souvent un bouton "Select" pour localiser l'objet

### Astuce 4 : Mode Play pour tester

- Lancer en mode Play (▶)
- Observer la Hiérarchie : les crews ennemis devraient apparaître
- Arrêter le mode Play (■)
- Les objets instanciés au runtime disparaissent (c'est normal)

---

## 🎯 Résumé ultra-rapide (3 étapes)

1. **BoatsManager** → Glisser `BoatEnemyC` vers `Boat Component Enemy`
2. **CrewsManager** → Glisser `CrewEnemy.prefab` (depuis Project) vers `Crew Enemy Prefab`
3. **CrewsManager** → Créer GameObject vide "EnemyCrews", puis glisser vers `Enemy Crews Parent`

**C'est tout !** 🎉

