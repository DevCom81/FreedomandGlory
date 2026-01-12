# Guide - Création du Popup de Loot

## 📋 Vue d'ensemble

Ce guide explique comment créer le popup UI qui s'affiche quand un trésor est looté, avec l'icône, le nom et le message "Bravo vous avez trouvé : [nom]".

## 🎨 Création du Popup dans Unity

### Étape 1: Créer la structure UI

1. **Dans votre Canvas**, créez un nouveau GameObject :
   ```
   Canvas
   └── LootPopup (GameObject vide)
   ```

2. **⚠️ IMPORTANT** : Le GameObject `LootPopup` doit être **ACTIF** (coché dans la hiérarchie)
   - C'est nécessaire pour que les coroutines fonctionnent
   - Seuls les enfants peuvent être inactifs

3. **Ajoutez un composant `Image`** au GameObject `LootPopup` :
   - C'est le fond du popup (cadre)
   - Configurez la couleur et l'image de fond selon votre style
   - Ajustez la taille (ex: Width: 400, Height: 200)

4. **Ajoutez le composant `LootPopupUI`** au GameObject `LootPopup`

### Étape 2: Créer les éléments enfants

**Structure recommandée:**
```
LootPopup (Image + LootPopupUI) ← DOIT ÊTRE ACTIF ✓
├── MessageText (TextMeshProUGUI) - "Bravo vous avez trouvé :"
├── Content (GameObject vide pour organiser)
│   ├── TreasureIcon (Image) - L'icône du trésor
│   └── TreasureNameText (TextMeshProUGUI) - Le nom du trésor
```

**⚠️ Note importante** : Le GameObject `LootPopup` avec le script `LootPopupUI` doit rester **actif** même quand le popup n'est pas affiché. Le script gère automatiquement l'activation/désactivation du panel.

**Création détaillée:**

1. **MessageText** (TextMeshProUGUI) :
   - Position: (0, 60, 0) - En haut
   - Text: "Bravo vous avez trouvé :"
   - Font Size: 18-20
   - Alignment: Center
   - Color: Selon votre style

2. **Content** (GameObject vide) :
   - Position: (0, 0, 0) - Centre
   - Utilisé pour organiser l'icône et le nom

3. **TreasureIcon** (Image) :
   - Parent: Content
   - Position: (-80, 0, 0) - À gauche
   - Width: 80, Height: 80
   - Preserve Aspect: ✓

4. **TreasureNameText** (TextMeshProUGUI) :
   - Parent: Content
   - Position: (20, 0, 0) - À droite de l'icône
   - Text: (sera rempli automatiquement)
   - Font Size: 16-18
   - Alignment: Left, Middle
   - Color: Selon votre style

### Étape 3: Configurer le LootPopupUI

Dans l'inspecteur du `LootPopupUI`, assignez :

- **Popup Panel**: Glissez le GameObject `LootPopup` lui-même
- **Treasure Icon**: Glissez le `TreasureIcon` (Image)
- **Treasure Name Text**: Glissez le `TreasureNameText` (TextMeshProUGUI)
- **Message Text**: Glissez le `MessageText` (TextMeshProUGUI)

**Settings:**
- **Message Prefix**: "Bravo vous avez trouvé :" (ou modifiez selon vos besoins)
- **Display Duration**: 2 (secondes d'affichage)
- **Fade In Duration**: 0.3 (secondes pour apparaître)
- **Fade Out Duration**: 0.3 (secondes pour disparaître)
- **Use Scale Animation**: ✓ (pour un effet de zoom)

### Étape 4: Lier le Popup au LootableBarrel

Pour chaque tonneau avec `LootableBarrel` :

1. Sélectionnez le tonneau
2. Dans l'inspecteur, section **Loot Popup**
3. **Loot Popup**: Glissez le GameObject `LootPopup` (celui avec le composant `LootPopupUI`)

## 🎨 Style Optionnel

### Pour un cadre plus joli :

1. **Image de fond** du `LootPopup` :
   - Utilisez un sprite de cadre/fenêtre
   - Ou un fond avec bordure
   - Couleur de fond semi-transparente

2. **Animation** :
   - Le script gère déjà le fade in/out et le scale
   - Vous pouvez ajuster la courbe `Scale Curve` dans l'inspecteur

3. **Position** :
   - Centrez le popup à l'écran
   - Ou positionnez-le en haut/bas selon votre préférence

## ✅ Checklist

- [ ] GameObject `LootPopup` créé avec Image et LootPopupUI
- [ ] `MessageText` créé et assigné
- [ ] `TreasureIcon` (Image) créé et assigné
- [ ] `TreasureNameText` créé et assigné
- [ ] Toutes les références assignées dans `LootPopupUI`
- [ ] `LootPopup` assigné dans chaque `LootableBarrel`
- [ ] Testé en jeu : le popup s'affiche quand on loot un tonneau

## 🔧 Personnalisation

### Changer le message :
Dans `LootPopupUI`, modifiez `Message Prefix` :
- "Bravo vous avez trouvé :"
- "Vous avez obtenu :"
- "Nouveau trésor :"
- etc.

### Changer la durée d'affichage :
- `Display Duration`: Temps en secondes (défaut: 2)
- `Fade In Duration`: Temps d'apparition (défaut: 0.3)
- `Fade Out Duration`: Temps de disparition (défaut: 0.3)

### Désactiver l'animation de scale :
- Décochez `Use Scale Animation` dans l'inspecteur

## 📝 Exemple de Hiérarchie Complète

```
Canvas
├── ... (autres UI)
└── LootPopup (Image + LootPopupUI)
    ├── MessageText (TextMeshProUGUI)
    │   Text: "Bravo vous avez trouvé :"
    └── Content (GameObject vide)
        ├── TreasureIcon (Image)
        │   Width: 80, Height: 80
        └── TreasureNameText (TextMeshProUGUI)
            Text: (auto)
```

## 🐛 Dépannage

**Le popup ne s'affiche pas:**
- Vérifiez que `LootPopup` est assigné dans le `LootableBarrel`
- Vérifiez que toutes les références sont assignées dans `LootPopupUI`
- ⚠️ **IMPORTANT**: Vérifiez que le GameObject `LootPopup` (avec le script) est **ACTIF** dans la hiérarchie
- Vérifiez la console pour des erreurs de coroutine

**Erreur "Coroutine couldn't be started because the game object is inactive":**
- Le GameObject avec le composant `LootPopupUI` doit être actif
- Vérifiez que le GameObject `LootPopup` n'est pas désactivé dans la hiérarchie
- Le script essaiera de l'activer automatiquement, mais il vaut mieux le garder actif manuellement

**L'icône ne s'affiche pas:**
- Vérifiez que le trésor a une icône assignée dans `SO_Treasure`
- Si pas d'icône, une couleur de fallback sera utilisée

**Le texte est coupé:**
- Ajustez la taille du `LootPopup` (Image)
- Ajustez la taille de la police
- Vérifiez les ancres et la taille des TextMeshProUGUI
