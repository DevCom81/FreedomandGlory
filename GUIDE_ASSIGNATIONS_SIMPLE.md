# Guide simple : Assignations Unity étape par étape

## 🎯 Objectif

Assigner 3 éléments dans Unity Editor pour que l'IA ennemie fonctionne.

---

## 📝 Étape 1 : Ouvrir la scène Battle

1. Dans Unity, aller dans le **Project** (panneau en bas)
2. Naviguer vers : `Assets/_/Scenes/`
3. **Double-cliquer** sur `Battle.unity`
4. Attendre que la scène se charge

---

## 📝 Étape 2 : Trouver le GameManager

### Méthode simple :

1. Regarder dans la **Hiérarchie** (panneau de gauche)
2. Chercher un GameObject qui contient "Manager" dans son nom
3. **Cliquer** dessus pour le sélectionner
4. Dans l'**Inspecteur** (panneau de droite), vous devriez voir plusieurs composants

### Si vous ne trouvez pas :

1. Dans la barre de recherche de la Hiérarchie (en haut), taper : `Manager`
2. Tous les GameObjects avec "Manager" dans le nom apparaîtront
3. Sélectionner celui qui semble être le principal

---

## 📝 Étape 3 : Assigner "Boat Component Enemy"

### 3.1 Trouver le composant BoatsManager

1. Dans l'**Inspecteur**, chercher le composant **`BoatsManager`**
2. Si le composant est replié (flèche ▶), **cliquer** dessus pour le déplier (flèche ▼)

### 3.2 Trouver le champ à assigner

Vous devriez voir :
```
BoatsManager (Script)
├── Boat Component Player: [BoatPlayerC]
└── Boat Component Enemy: None (Boat Component) ← ICI
```

### 3.3 Trouver le bateau ennemi dans la scène

1. Dans la **Hiérarchie**, chercher un GameObject qui contient "Enemy" dans son nom
   - Exemples : `BoatEnemyC`, `BoatEnemyA`, etc.
2. **Cliquer** sur ce GameObject pour le sélectionner
3. Dans l'**Inspecteur**, vérifier qu'il a un composant **`Boat Component`**

### 3.4 Faire l'assignation

**Méthode la plus simple :**

1. **Sélectionner** le GameObject du bateau ennemi dans la **Hiérarchie**
2. **Maintenir le clic** et **faire glisser** vers le champ `Boat Component Enemy` dans l'**Inspecteur**
3. **Relâcher** le clic
4. Le champ devrait maintenant afficher le nom du bateau au lieu de "None"

**Alternative :**

1. Dans l'**Inspecteur**, avec le `BoatsManager` visible
2. **Cliquer** sur le **petit cercle** à droite du champ `Boat Component Enemy`
3. Une fenêtre s'ouvre
4. **Double-cliquer** sur le GameObject du bateau ennemi dans la liste

### ✅ Vérification

Le champ devrait maintenant afficher :
```
Boat Component Enemy: BoatEnemyC (BoatComponent)
```

---

## 📝 Étape 4 : Assigner "Crew Enemy Prefab"

### 4.1 Trouver le composant CrewsManager

1. Dans l'**Inspecteur**, toujours sur le même GameObject
2. Chercher le composant **`CrewsManager`**
3. **Déplier** le composant si nécessaire

### 4.2 Trouver le champ à assigner

Vous devriez voir :
```
CrewsManager (Script)
├── Crews: [Array avec plusieurs crews]
├── Crew Enemy Prefab: None (Game Object) ← ICI
└── Enemy Crews Parent: None (Transform) ← ICI (étape suivante)
```

### 4.3 Trouver le préfab CrewEnemy

1. Dans le **Project** (panneau en bas), naviguer vers :
   ```
   Assets
   └── _/
       └── Content/
           └── Prefabs/
               └── Crews/
   ```
2. Chercher le fichier : **`CrewEnemy.prefab`**
3. Si vous ne le trouvez pas, chercher dans `Assets/_/Content/Prefabs/Crews/`

### 4.4 Faire l'assignation

**Méthode la plus simple :**

1. Dans le **Project**, **cliquer** sur `CrewEnemy.prefab`
2. **Maintenir le clic** et **faire glisser** vers le champ `Crew Enemy Prefab` dans l'**Inspecteur**
3. **Relâcher** le clic
4. Le champ devrait maintenant afficher "CrewEnemy (GameObject)"

**Alternative :**

1. Dans l'**Inspecteur**, **cliquer** sur le **petit cercle** à droite du champ
2. Dans la fenêtre, naviguer vers `Assets/_/Content/Prefabs/Crews/`
3. **Double-cliquer** sur `CrewEnemy.prefab`

### ✅ Vérification

Le champ devrait maintenant afficher :
```
Crew Enemy Prefab: CrewEnemy (GameObject)
```

---

## 📝 Étape 5 : Assigner "Enemy Crews Parent"

### 5.1 Comprendre ce qu'on assigne

`Enemy Crews Parent` est un **GameObject vide** qui servira de **dossier** pour organiser les crews ennemis dans la hiérarchie.

### 5.2 Créer le GameObject parent

**Option A : Créer un enfant du bateau ennemi (recommandé)**

1. Dans la **Hiérarchie**, **sélectionner** le GameObject du bateau ennemi (ex: `BoatEnemyC`)
2. **Clic droit** sur ce GameObject
3. Dans le menu, choisir : **`Create Empty`** (ou **`Créer > Créer un objet vide`**)
4. Un nouveau GameObject apparaît comme enfant
5. **Renommer** ce GameObject : **`EnemyCrews`**
   - Pour renommer : **clic droit** > **Rename** ou **F2**

**Option B : Créer à la racine de la scène**

1. Dans la **Hiérarchie**, **clic droit** dans un espace vide (pas sur un GameObject)
2. Choisir : **`Create Empty`**
3. **Renommer** : **`EnemyCrews`**

### 5.3 Faire l'assignation

1. Dans l'**Inspecteur**, avec le `CrewsManager` visible
2. **Faire glisser** le GameObject `EnemyCrews` (de la Hiérarchie) vers le champ `Enemy Crews Parent`
3. **Relâcher** le clic

### ✅ Vérification

Le champ devrait maintenant afficher :
```
Enemy Crews Parent: EnemyCrews (Transform)
```

---

## 🎉 C'est terminé !

### Vérification finale

Vérifier que les 3 champs sont assignés :

1. ✅ **BoatsManager** → `Boat Component Enemy` : assigné
2. ✅ **CrewsManager** → `Crew Enemy Prefab` : assigné
3. ✅ **CrewsManager** → `Enemy Crews Parent` : assigné

### Sauvegarder

1. **Sauvegarder** la scène : **`Ctrl+S`** (Windows) ou **`Cmd+S`** (Mac)
2. Ou menu : **`File > Save`**

### Tester

1. **Lancer** la scène en mode Play (bouton ▶ en haut)
2. Observer dans la **Hiérarchie** :
   - Les crews ennemis devraient apparaître sous `EnemyCrews`
   - Les canons ennemis devraient tirer automatiquement

---

## 🆘 Aide rapide

### Je ne trouve pas le GameManager

- Chercher dans la Hiérarchie avec la recherche : taper "Manager"
- Il pourrait être dans un dossier ou être un préfab instancié

### Je ne trouve pas le bateau ennemi

- Il pourrait ne pas être dans la scène
- Solution : Faire glisser le préfab `BoatEnemyC.prefab` depuis le Project vers la Hiérarchie

### Je ne trouve pas CrewEnemy.prefab

- Vérifier le chemin : `Assets/_/Content/Prefabs/Crews/CrewEnemy.prefab`
- Si absent, utiliser un autre préfab de crew temporairement

### Le drag & drop ne fonctionne pas

- Utiliser le sélecteur d'objets (petit cercle) à la place
- Vérifier que vous glissez depuis le bon panneau (Hiérarchie ou Project)

---

## 📋 Résumé ultra-rapide

1. **Ouvrir** `Battle.unity`
2. **Sélectionner** le GameManager dans la Hiérarchie
3. **BoatsManager** → Glisser le bateau ennemi vers `Boat Component Enemy`
4. **CrewsManager** → Glisser `CrewEnemy.prefab` vers `Crew Enemy Prefab`
5. **CrewsManager** → Créer un GameObject vide "EnemyCrews" et le glisser vers `Enemy Crews Parent`
6. **Sauvegarder** et **Tester**

Voilà ! 🎯

