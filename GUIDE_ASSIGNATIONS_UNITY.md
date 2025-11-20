# Guide détaillé des assignations Unity pour l'IA ennemie

## 📍 Vue d'ensemble

Il y a **3 assignations principales** à faire dans Unity Editor pour que l'IA ennemie fonctionne :

1. **BoatsManager** → `Boat Component Enemy`
2. **CrewsManager** → `Crew Enemy Prefab`
3. **CrewsManager** → `Enemy Crews Parent`

---

## 🎯 Étape 1 : Trouver les Managers dans la scène Battle

### 1.1 Ouvrir la scène Battle

1. Dans Unity Editor, ouvrir la scène : `Assets/_/Scenes/Battle.unity`
2. Attendre que la scène se charge complètement

### 1.2 Localiser le GameManager ou SystemGameManager

**Méthode 1 : Par la hiérarchie**
1. Regarder dans la **Hiérarchie** (panneau de gauche)
2. Chercher un GameObject nommé :
   - `GameManager`
   - `SystemGameManager`
   - Ou un GameObject qui contient ces composants

**Méthode 2 : Par recherche**
1. Dans la barre de recherche de la Hiérarchie, taper : `GameManager`
2. Ou utiliser le raccourci : `Ctrl+F` (Windows) / `Cmd+F` (Mac)
3. Sélectionner le GameObject trouvé

**Méthode 3 : Si c'est un préfab instancié**
1. Chercher dans la Hiérarchie un GameObject qui pourrait être le préfab `GameManager`
2. Il pourrait être dans un dossier comme `Managers` ou `System`

### 1.3 Vérifier les composants

Une fois le GameObject sélectionné :
1. Regarder dans l'**Inspecteur** (panneau de droite)
2. Vérifier qu'il contient :
   - `BoatsManager` (composant)
   - `CrewsManager` (composant)
   - Et d'autres managers

---

## 🚢 Étape 2 : Assigner Boat Component Enemy dans BoatsManager

### 2.1 Sélectionner le BoatsManager

1. Dans l'**Inspecteur**, trouver le composant `BoatsManager`
2. Si le composant est replié (flèche vers la droite), cliquer dessus pour le déplier

### 2.2 Trouver le champ "Boat Component Enemy"

Dans le composant `BoatsManager`, vous devriez voir :
- `Boat Component Player` : [déjà assigné probablement]
- `Boat Component Enemy` : [None (Boat Component)] ← **À assigner**

### 2.3 Trouver le BoatComponent du bateau ennemi dans la scène

**Option A : Le bateau ennemi est déjà dans la scène**

1. Dans la **Hiérarchie**, chercher un GameObject nommé :
   - `BoatEnemyC`
   - `BoatEnemyA`
   - `BoatEnemyB`
   - `BoatEnemyD`
   - Ou un nom similaire avec "Enemy"

2. Sélectionner ce GameObject

3. Dans l'**Inspecteur**, vérifier qu'il a un composant `Boat Component`

4. **Notez le nom exact** du GameObject (ex: "BoatEnemyC")

**Option B : Le bateau ennemi n'est pas dans la scène (préfab)**

1. Dans le **Project** (panneau en bas), naviguer vers :
   ```
   Assets/_/Content/Prefabs/Boats/BoatsEnemy/
   ```

2. Trouver le préfab du bateau ennemi (ex: `BoatEnemyC.prefab`)

3. **Faire glisser** le préfab dans la **Hiérarchie** pour l'instancier dans la scène

4. Sélectionner l'instance créée dans la Hiérarchie

5. Vérifier qu'elle a un composant `Boat Component`

### 2.4 Faire l'assignation

**Méthode 1 : Drag & Drop (recommandé)**

1. Dans l'**Inspecteur**, avec le `BoatsManager` visible
2. Trouver le champ `Boat Component Enemy`
3. **Faire glisser** le GameObject du bateau ennemi (de la Hiérarchie) vers ce champ
4. Le champ devrait maintenant afficher le nom du GameObject au lieu de "None"

**Méthode 2 : Par le sélecteur d'objets**

1. Cliquer sur le **cercle** à droite du champ `Boat Component Enemy`
2. Une fenêtre de sélection s'ouvre
3. Chercher le GameObject du bateau ennemi dans la liste
4. Double-cliquer dessus pour l'assigner

**Méthode 3 : Par le bouton "Select"**

1. Cliquer sur le **bouton "Select"** (si présent) à côté du champ
2. Cela sélectionne le GameObject dans la Hiérarchie
3. Puis utiliser la Méthode 1 pour l'assigner

### 2.5 Vérification

Après l'assignation, le champ devrait afficher :
```
Boat Component Enemy: BoatEnemyC (BoatComponent)
```

✅ **Étape 2 terminée !**

---

## 👥 Étape 3 : Assigner Crew Enemy Prefab dans CrewsManager

### 3.1 Sélectionner le CrewsManager

1. Dans l'**Inspecteur**, trouver le composant `CrewsManager`
2. Déplier le composant si nécessaire

### 3.2 Trouver le champ "Crew Enemy Prefab"

Dans le composant `CrewsManager`, vous devriez voir :
- `Crews` : [array avec les crews joueur]
- `Crew Enemy Prefab` : [None (Game Object)] ← **À assigner**
- `Enemy Crews Parent` : [None (Transform)] ← **À assigner (étape suivante)**

### 3.3 Localiser le préfab CrewEnemy

1. Dans le **Project**, naviguer vers :
   ```
   Assets/_/Content/Prefabs/Crews/
   ```

2. Chercher le préfab : `CrewEnemy.prefab`

3. **Vérifier** que ce préfab existe bien :
   - Si oui, continuer
   - Si non, il faudra le créer ou utiliser un autre préfab de crew

### 3.4 Faire l'assignation

**Méthode 1 : Drag & Drop depuis le Project**

1. Dans l'**Inspecteur**, avec le `CrewsManager` visible
2. Trouver le champ `Crew Enemy Prefab`
3. Dans le **Project**, sélectionner `CrewEnemy.prefab`
4. **Faire glisser** le préfab depuis le Project vers le champ `Crew Enemy Prefab`
5. Le champ devrait maintenant afficher : `CrewEnemy (GameObject)`

**Méthode 2 : Par le sélecteur d'objets**

1. Cliquer sur le **cercle** à droite du champ `Crew Enemy Prefab`
2. Dans la fenêtre qui s'ouvre, naviguer vers :
   ```
   Assets/_/Content/Prefabs/Crews/
   ```
3. Sélectionner `CrewEnemy.prefab`
4. Cliquer sur "Select"

### 3.5 Vérification

Après l'assignation, le champ devrait afficher :
```
Crew Enemy Prefab: CrewEnemy (GameObject)
```

✅ **Étape 3 terminée !**

---

## 📁 Étape 4 : Assigner Enemy Crews Parent dans CrewsManager

### 4.1 Comprendre ce qu'est "Enemy Crews Parent"

`Enemy Crews Parent` est un **Transform** (un GameObject) qui servira de **parent** pour tous les crews ennemis instanciés. C'est là que les crews ennemis apparaîtront dans la hiérarchie.

### 4.2 Options pour créer le parent

**Option A : Utiliser le BoatComponentEnemy comme parent (recommandé)**

1. Dans la **Hiérarchie**, sélectionner le GameObject du bateau ennemi (ex: `BoatEnemyC`)
2. **Clic droit** sur ce GameObject
3. Sélectionner : `Create Empty` (ou `Créer > Créer un objet vide`)
4. Un nouveau GameObject vide est créé comme enfant
5. **Renommer** ce GameObject : `EnemyCrews` (ou `CrewsEnemy`)
6. **Notez** ce GameObject pour l'assignation

**Option B : Créer un parent séparé dans la scène**

1. Dans la **Hiérarchie**, **clic droit** sur un GameObject racine (ou dans l'espace vide)
2. Sélectionner : `Create Empty`
3. **Renommer** : `EnemyCrews`
4. **Positionner** ce GameObject où vous voulez (ou le laisser à l'origine)
5. Ce GameObject servira uniquement de conteneur pour les crews

**Option C : Utiliser un GameObject existant**

Si vous avez déjà un GameObject qui pourrait servir de parent (ex: un dossier "Enemy" ou "Crews"), vous pouvez l'utiliser directement.

### 4.3 Faire l'assignation

1. Dans l'**Inspecteur**, avec le `CrewsManager` visible
2. Trouver le champ `Enemy Crews Parent`
3. **Faire glisser** le GameObject parent (de la Hiérarchie) vers ce champ
4. Le champ devrait maintenant afficher le nom du GameObject

**Exemple :**
```
Enemy Crews Parent: EnemyCrews (Transform)
```

### 4.4 Vérification

Après l'assignation :
- Le champ affiche le nom du GameObject parent
- Vous pouvez vérifier en jouant la scène : les crews ennemis devraient apparaître comme enfants de ce GameObject

✅ **Étape 4 terminée !**

---

## 🔍 Vérification finale

### Checklist de vérification

Avant de tester, vérifier que :

- [ ] **BoatsManager** :
  - [ ] `Boat Component Player` est assigné
  - [ ] `Boat Component Enemy` est assigné (pas "None")

- [ ] **CrewsManager** :
  - [ ] `Crews` contient les crews joueur
  - [ ] `Crew Enemy Prefab` est assigné (pas "None")
  - [ ] `Enemy Crews Parent` est assigné (pas "None")

- [ ] **BoatComponent du bateau ennemi** :
  - [ ] A un composant `AiBoatComponent` assigné
  - [ ] Les `Zone Components` sont assignés
  - [ ] Les zones contiennent des `Task Components` (canons, etc.)

### Test rapide

1. **Sauvegarder** la scène : `Ctrl+S` (Windows) / `Cmd+S` (Mac)
2. **Lancer** la scène en mode Play
3. **Observer** dans la Hiérarchie :
   - Les crews ennemis devraient apparaître sous `Enemy Crews Parent`
   - Les canons ennemis devraient tirer automatiquement
4. **Vérifier la Console** pour des erreurs ou warnings

---

## 🐛 Dépannage

### Problème : "Boat Component Enemy" reste "None"

**Solutions :**
1. Vérifier que le bateau ennemi est bien dans la scène
2. Vérifier que le GameObject a bien un composant `Boat Component`
3. Essayer de réassigner en utilisant le sélecteur d'objets (cercle)
4. Vérifier qu'il n'y a pas d'erreurs dans la Console

### Problème : "Crew Enemy Prefab" ne trouve pas le préfab

**Solutions :**
1. Vérifier que le préfab existe bien dans `Assets/_/Content/Prefabs/Crews/`
2. Vérifier que le préfab n'est pas corrompu (icône cassée)
3. Essayer de réimporter le préfab : clic droit > `Reimport`
4. Vérifier que le préfab a bien un composant `CrewComponent`

### Problème : Les crews ennemis ne s'instancient pas

**Solutions :**
1. Vérifier que `Crew Enemy Prefab` est assigné
2. Vérifier que `Enemy Crews Parent` est assigné
3. Vérifier la Console pour des erreurs
4. Vérifier que le `BoatEnnemy` a des `Seconds` dans le `GameState`

### Problème : L'IA ne tire pas

**Solutions :**
1. Vérifier que le `BoatComponent` a un `AiBoatComponent` assigné
2. Vérifier que les zones ont des `TaskCanonComponent`
3. Vérifier les paramètres `Shoot Min Interval` et `Shoot Max Interval`
4. Attendre quelques secondes (le tir n'est pas immédiat)

### Problème : L'IA ne répare pas les incidents

**Solutions :**
1. Vérifier que `Enable Maintenance AI` est à `true` dans `AiBoatComponent`
2. Vérifier que les crews ennemis sont bien instanciés
3. Vérifier que les incidents ont des tâches associées
4. Vérifier la Console pour des erreurs

---

## 📸 Exemple visuel de la structure

```
Hiérarchie (exemple) :
├── GameManager
│   ├── BoatsManager (composant)
│   │   ├── Boat Component Player: [BoatPlayerC]
│   │   └── Boat Component Enemy: [BoatEnemyC] ← Assigné
│   └── CrewsManager (composant)
│       ├── Crews: [Crew1, Crew2, ...]
│       ├── Crew Enemy Prefab: [CrewEnemy] ← Assigné
│       └── Enemy Crews Parent: [EnemyCrews] ← Assigné
│
├── BoatEnemyC
│   ├── BoatComponent (composant)
│   │   ├── Zone Components: [...]
│   │   └── Ai Boat Component: [AiBoatComponent] ← Déjà présent
│   ├── Zone Part 1
│   ├── Zone Part 2
│   ├── Zone Part 3
│   ├── Zone Part 4
│   └── EnemyCrews ← Parent pour les crews
│       ├── CrewEnemy(Clone) ← Instancié automatiquement
│       └── CrewEnemy(Clone) ← Instancié automatiquement
```

---

## 💡 Astuces

1. **Organisation** : Créer un dossier "Enemy" dans la hiérarchie pour mieux organiser
2. **Nommage** : Utiliser des noms clairs comme "EnemyCrews" plutôt que "Parent"
3. **Vérification** : Toujours vérifier la Console après chaque assignation
4. **Sauvegarde** : Sauvegarder régulièrement pendant les assignations
5. **Test progressif** : Tester après chaque assignation plutôt que tout à la fin

---

## ✅ Résumé rapide

1. **BoatsManager** → `Boat Component Enemy` = GameObject du bateau ennemi dans la scène
2. **CrewsManager** → `Crew Enemy Prefab` = Préfab `CrewEnemy.prefab` depuis le Project
3. **CrewsManager** → `Enemy Crews Parent` = GameObject parent (vide) pour organiser les crews ennemis

Une fois ces 3 assignations faites, l'IA ennemie devrait fonctionner automatiquement ! 🎉

