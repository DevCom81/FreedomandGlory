# SHOP UI - GUIDE ULTRA DETAILLE DEBUTANT (UNITY)

But: reproduire une UI boutique proche de la demo:
- marchand a gauche,
- liste a droite,
- dialogue en bas,
- or en haut a droite.

Ce guide te dit EXACTEMENT:
- quoi creer (Empty, Panel, Image, Button, TMP, Scroll View),
- dans quel ordre,
- quelles valeurs de RectTransform mettre,
- quels composants/scripts ajouter,
- quels champs Inspector remplir.

---

## 0) Avant de commencer (obligatoire)

1. Ouvre ta scene Unity.
2. Verifie que tu as un `EventSystem` dans la Hierarchy.
   - Si non: `GameObject > UI > Event System`.
3. Verifie que TextMeshPro est importe.
   - Si Unity te propose "Import TMP Essentials", accepte.
4. Dans le Project, cree les dossiers si besoin:
   - `Assets/Resources/ShopSO`
   - `Assets/Prefabs/UI/Shop`

---

## 1) Creer la base Canvas

### 1.1 Creer Canvas
1. `Hierarchy > clic droit > UI > Canvas`
2. Renomme: `Canvas_Shop`
3. Sur `Canvas`:
   - `Render Mode`: `Screen Space - Overlay`
   - `Canvas Scaler`:
     - `UI Scale Mode`: `Scale With Screen Size`
     - `Reference Resolution`: `1920 x 1080`
     - `Screen Match Mode`: `Match Width Or Height`
     - `Match`: `0.5`

### 1.2 Creer le panneau racine de boutique
1. `Hierarchy > clic droit sur Canvas_Shop > Create Empty`
2. Renomme: `ShopPanel`
3. `RectTransform` de `ShopPanel`:
   - Anchors: min `(0,0)` max `(1,1)` (plein ecran)
   - Left `0`, Right `0`, Top `0`, Bottom `0`
   - Pivot `0.5, 0.5`
4. Ajoute composant `Canvas Group` (utile pour transitions futures).

---

## 2) Construire la maquette visuelle exacte (UI pure)

## IMPORTANT
- Quand je dis "creer un Panel": `UI > Panel`
- Quand je dis "creer un Image": `UI > Image`
- Quand je dis "creer un TMP": `UI > Text - TextMeshPro`
- Quand je dis "creer un Button": `UI > Button - TextMeshPro`

### 2.1 Fond general (plein ecran)
1. Dans `ShopPanel`: `UI > Image`
2. Renomme: `BackgroundImage`
3. RectTransform:
   - Anchors min `(0,0)` max `(1,1)`
   - Left `0`, Right `0`, Top `0`, Bottom `0`
4. Composant Image:
   - Color: blanc (ou teinte legere)
   - Sprite: laisse vide (le script `ShopGeneralUI` mettra le sprite du `ShopSO`)

### 2.2 Zone marchand gauche
1. Dans `ShopPanel`: `UI > Image`
2. Renomme: `SalesmanImage`
3. RectTransform:
   - Anchor Preset: `Middle Left`
   - Pos X `220`, Pos Y `20`
   - Width `420`, Height `760`
   - Pivot `0.5, 0.5`
4. Image:
   - Preserve Aspect: ON
   - Sprite: vide (rempli par script)

### 2.3 Bandeau dialogue bas
1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `DialogueBar`
3. RectTransform:
   - Anchors min `(0.02, 0.02)` max `(0.98, 0.22)`
   - Left `0`, Right `0`, Top `0`, Bottom `0`
   - Height visuelle ~200 selon ecran
4. Image (du panel):
   - Couleur conseillee: noir alpha 170 (ex `RGBA 0,0,0,170`)

5. Dans `DialogueBar`: `UI > Text - TextMeshPro`
6. Renomme: `DialogueText`
7. RectTransform de `DialogueText`:
   - Anchors min `(0,0)` max `(1,1)`
   - Left `35`, Right `-35`, Top `-20`, Bottom `20`
8. TMP:
   - Font Size `36` (ajuste ensuite)
   - Alignment `Midline Left`
   - Wrapping ON
   - Text initial: `Bienvenue capitaine.`

### 2.4 Or en haut droite
1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `MoneyHUD`
3. RectTransform:
   - Anchor Preset: `Top Right`
   - Pos X `-190`, Pos Y `-70`
   - Width `320`, Height `100`
4. Image:
   - Couleur sombre semi-transparente

5. Dans `MoneyHUD`: `UI > Text - TextMeshPro`
6. Renomme: `MoneyText`
7. RectTransform:
   - Anchor stretch vertical gauche-droite (plein panel)
   - Left `20`, Right `-20`, Top `-10`, Bottom `10`
8. TMP:
   - Text: `3 000`
   - Font Size `42`
   - Alignment `Midline Right`

9. Dans `MoneyHUD`: `UI > Text - TextMeshPro`
10. Renomme: `MoneyDeltaText`
11. RectTransform:
   - meme base que `MoneyText`
12. TMP:
   - Text: `-200`
   - Font Size `36`
   - Alignment `Midline Right`
   - Couleur rouge
   - Objet actif: ON (le script le cache au demarrage)

### 2.5 Menu principal a droite (4 boutons)
1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `MainMenuBar`
3. RectTransform:
   - Anchors min `(0.68, 0.35)` max `(0.96, 0.85)`
4. Image: couleur noire alpha ~140
5. Ajoute composant `Canvas Group`

6. Dans `MainMenuBar`, cree **4** boutons TMP (dans cet ordre pour coller au script) :
   - `BuyButton` (texte conseille: `Ameliorations` ou `Competences` — ouvre les stats bateau)
   - `SuppliesButton` (texte: `Fournitures` — ouvre le panneau boulets / planches / eau)
   - `SellButton` (texte: `Vendre`)
   - `BackButton` (texte: `Fermer`)

7. **Option A — placement manuel (Top Stretch)** — decale chaque bouton vers le bas :
   - `BuyButton`: Left `30`, Right `-30`, **Pos Y** `-30`, Height `75`
   - `SuppliesButton`: Left `30`, Right `-30`, **Pos Y** `-120`, Height `75`
   - `SellButton`: Left `30`, Right `-30`, **Pos Y** `-210`, Height `75`
   - `BackButton`: Left `30`, Right `-30`, **Pos Y** `-300`, Height `75`

8. **Option B — Vertical Layout Group (recommande)**  
   - Cree un enfant `ButtonsContainer` sous `MainMenuBar`, RectTransform plein parent (anchors 0-1, offsets 0).  
   - Sur `ButtonsContainer`: `Vertical Layout Group` (Spacing `12`, Padding `24`, Child Force Expand Width ON, Height OFF).  
   - Mets les 4 boutons **dans** `ButtonsContainer`. Sur chaque bouton: `Layout Element` → `Preferred Height` `72`.

### 2.5bis Panneau fournitures `SuppliesScreen` (NOUVEAU)
Meme zone que `UpgradeScreen` / `SellScreen` (un seul visible a la fois).

1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `SuppliesScreen`
3. `RectTransform`:
   - Anchors min `(0.58, 0.20)` max `(0.97, 0.90)` (identique a `UpgradeScreen`)
4. Image: fond sombre (alpha ~140)
5. Ajoute `Canvas Group` (obligatoire pour `ShopSuppliesUI`)

6. **Titre (optionnel)**  
   - Sous `SuppliesScreen`: `UI > Text - TextMeshPro`, nom `SuppliesTitle`  
   - Anchors top stretch, Top `-15`, Height `40`, texte: `Fournitures`

7. **Conteneur boutons** — cree un Empty UI ou Panel enfant :
   - Nom: `SuppliesButtonsContainer`
   - RectTransform:
     - Anchors min `(0.05, 0.18)` max `(0.95, 0.88)`
     - Left `0`, Right `0`, Top `0`, Bottom `0`
   - Ajoute `Vertical Layout Group`:
     - Child Alignment: `Upper Center`
     - Spacing: `14`
     - Padding: Left `20`, Right `20`, Top `20`, Bottom `20`
     - **Control Child Size: Width ON, Height ON** (les deux — sinon les lignes peuvent se superposer)
     - **Child Force Expand: Width ON, Height OFF** (important : ne pas étirer en hauteur)

8. Dans `SuppliesButtonsContainer`, cree **3 lignes** (une par ressource). Chaque ligne = un **Panel** ou **Horizontal Layout** :

   **Ligne Boulets** — `CannonballRow` (Panel)
   - Sur le **Panel ligne** : `Layout Element` → `Min Height` `72`, `Preferred Height` `80`, `Flexible Height` `0`
   - `RectTransform` de la ligne : si tout se superpose, **Reset** puis laisse le parent layout gérer, ou ancres **Top Stretch** (largeur seule), **pas** « stretch » sur toute la hauteur du parent
   - `Horizontal Layout Group` sur la ligne: Spacing `12`, Child Alignment Middle Center ; **Control Child Size** Width/Height selon tes enfants (souvent Width ON pour les labels/boutons)
   - Enfants de `CannonballRow`:
     - `CannonballLabel` (`TMP`) — le script remplit le texte (ex: `Boulets +10 — 150 or`)
     - `CannonballButton` (`Button - TextMeshPro`) — texte bouton: `Acheter` (ou laisse vide si tout est dans le label)

   **Ligne Planches** — `PlankRow` (meme structure)
   - `PlankLabel` (TMP)
   - `PlankButton` (Button TMP)

   **Ligne Eau** — `WaterRow` (meme structure)
   - `WaterLabel` (TMP)
   - `WaterButton` (Button TMP)

   Variante simple (moins de TMP separes): un seul TMP par ligne **dans** le bouton (enfant du Button), et laisse `CannonballLabel` etc. vides dans l’Inspector — dans ce cas assigne seulement les **3 boutons** dans `ShopSuppliesUI` et laisse les labels vides (le joueur voit le texte du bouton; pour mettre a jour prix/quantite il faut les labels assignes **ou** modifier le texte du bouton par un petit script — le script actuel met a jour **uniquement** les champs `cannonballLabel` / `plankLabel` / `waterLabel` s’ils sont assignes).

   **Recommandation:** assigne bien les **3 TMP** `CannonballLabel`, `PlankLabel`, `WaterLabel` pour que `RefreshFromShop` affiche prix et quantites.

9. **Bouton Retour**  
   - Sous `SuppliesScreen` (pas dans le VerticalLayout des lignes si tu veux le fixer en bas) :  
   - `SuppliesBackButton` (`Button - TextMeshPro`, texte `Retour`)  
   - RectTransform: Anchor `Bottom Center`, Pos Y `40`, Width `200`, Height `50`

10. **Etat initial**  
   - Desactive `SuppliesScreen` visuellement au debut OU laisse `Shop` le masquer: dans l’Inspector du `Canvas Group` de `SuppliesScreen`, mets **Alpha = 0** et decoche `Interactable` / `Blocks Raycasts` **ou** laisse le script `Shop` appeler `Hide(true)` au `Start` (deja gere si `Shop` est present).

11. Ajoute le script **`ShopSuppliesUI`** sur **`SuppliesScreen`** (racine du panneau, pas sur le container).

#### Depannage : les 3 lignes se superposent
1. Sur **`SuppliesButtonsContainer`** → `Vertical Layout Group` : **Control Child Size** = **Width + Height cochés** ; **Child Force Expand Height** = **décoché**.
2. Sur **chaque** ligne (`CannonballRow`, `PlankRow`, `WaterRow`) : composant **`Layout Element`** avec **Preferred Height** (ex. `80`) et **Flexible Height** `0`.
3. Ouvre le **RectTransform** de chaque ligne : si **Left/Right/Top/Bottom** sont à `0` avec ancres plein écran (**stretch** sur toute la hauteur du parent), **remplace** par le preset **Top** ou **Top Stretch** (une seule bande en haut), ou **Reset** le RectTransform puis refais glisser la ligne sous le container (Unity recalcule souvent mieux).
4. Verifie que les **3 lignes sont bien des enfants directs** de `SuppliesButtonsContainer` (pas toutes au meme niveau que lui sous `SuppliesScreen` sans layout).

### 2.6 Ecran upgrades (droite)
1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `UpgradeScreen`
3. RectTransform:
   - Anchors min `(0.58, 0.20)` max `(0.97, 0.90)`
4. Image: noir alpha ~140
5. Ajoute `Canvas Group`

6. Dans `UpgradeScreen`, cree 7 boutons TMP:
   - `HullButton`
   - `FloodButton`
   - `ArtilleryButton`
   - `ManeuveringButton`
   - `FireButton`
   - `CargoButton`
   - `UpgradeBackButton` (texte: `Retour`)

7. Place-les verticalement (valeurs conseillees):
   - Top de depart `-30`, Height `70`, Espacement `15`
   - Tous en stretch horizontal: Left `25`, Right `-25`
   - Le dernier (`UpgradeBackButton`) tout en bas.

### 2.7 Boite de detail upgrade
1. Dans `UpgradeScreen`: `UI > Panel`
2. Renomme: `UpgradeDetailPanel`
3. RectTransform:
   - Anchors min `(0.03, 0.03)` max `(0.97, 0.30)`
4. Image: un peu plus claire
5. Ajoute `Canvas Group`

6. Dans `UpgradeDetailPanel` ajoute:
   - TMP `NameText`
   - TMP `DescriptionText`
   - TMP `CostText`
   - Button TMP `UpgradeBuyButton` (texte `Acheter`)

7. Position conseillée:
   - `NameText`: Top stretch, Top `-10`, Height `35`
   - `DescriptionText`: stretch, Top `-50`, Bottom `55`
   - `CostText`: Bottom Left, X `15`, Y `15`, W `180`, H `30`
   - `UpgradeBuyButton`: Bottom Right, X `-90`, Y `18`, W `170`, H `42`

### 2.8 Ecran vente a droite (Scroll View)
1. Dans `ShopPanel`: `UI > Panel`
2. Renomme: `SellScreen`
3. RectTransform:
   - Anchors min `(0.58, 0.20)` max `(0.97, 0.90)` (meme zone que UpgradeScreen)
4. Image sombre
5. Ajoute `Canvas Group`

6. Dans `SellScreen`: `UI > Scroll View`
7. Renomme: `SellScrollView`
8. RectTransform:
   - Anchors min `(0.04, 0.18)` max `(0.96, 0.96)`

9. Dans `SellScreen`, ajoute 2 boutons TMP:
   - `SellBackButton` (texte `Retour`)
   - `SellConfirmButton` (texte `Vendre`)
10. RectTransform:
   - `SellBackButton`: bas gauche, X `90`, Y `35`, W `160`, H `55`
   - `SellConfirmButton`: bas droite, X `-90`, Y `35`, W `160`, H `55`

11. Dans le `SellScrollView/Viewport/Content`:
   - Ajoute `Vertical Layout Group`
   - Ajoute `Content Size Fitter`
     - Horizontal Fit: `Unconstrained`
     - Vertical Fit: `Preferred Size`
   - Width du Content: ~`620`

---

## 3) Creer le prefab de ligne de vente (ShopSellItemUI)

1. Dans `Hierarchy`, cree un objet UI vide sous `SellScreen`:
   - `UI > Panel`
   - Renomme: `ShopSellItemRow`
2. RectTransform:
   - Width `620`, Height `90`
3. Dans `ShopSellItemRow`, cree:
   - `Icon` (Image)
   - `QuantityText` (TMP)
   - `PriceText` (TMP)
   - `SelectHighlight` (Image en surcouche)
   - `RowButton` (Button TMP) couvrant toute la ligne (texte vide)

4. Position conseillee:
   - `Icon`: left `15`, center Y, size `64x64`
   - `QuantityText`: left `100`, center Y, W `120`, H `40`, texte `x1`
   - `PriceText`: right `-20`, center Y, W `160`, H `40`, align right
   - `SelectHighlight`: stretch total, couleur jaune alpha 60, objet actif ON (le script le cache au Awake)
   - `RowButton`: stretch total, couleur alpha 0 (transparent)

5. Ajoute script `ShopSellItemUI` sur `ShopSellItemRow`.
6. Renseigne les champs:
   - `Button` -> `RowButton` (component Button)
   - `Image` -> `Icon`
   - `Quantity Text` -> `QuantityText`
   - `Price Text` -> `PriceText`
   - `Selection Highlight` -> `SelectHighlight`

7. Glisse `ShopSellItemRow` vers `Assets/Prefabs/UI/Shop` pour creer le prefab:
   - nom: `ShopSellItemUI.prefab`
8. Supprime `ShopSellItemRow` de la scene (on instanciera le prefab runtime).

---

## 4) Ajouter les scripts UI et remplir tous les champs

## 4.1 ShopGeneralUI
Sur un objet `GeneralVisuals` (Create Empty sous `ShopPanel`):
- Ajoute script `ShopGeneralUI`
- `Background` -> `BackgroundImage` (Image)
- `Salesman` -> `SalesmanImage` (Image)

## 4.2 ShopTextUI
Sur `DialogueBar`:
- Ajoute script `ShopTextUI`
- `Text` -> `DialogueText` (TMP_Text)
- `Tween Scale Bump` -> optionnel (laisser vide si tu n'as pas ce composant)

## 4.3 ShopMoneyUI
Sur `MoneyHUD`:
- Ajoute script `ShopMoneyUI`
- `Money Text` -> `MoneyText`
- `Remove Money Text` -> `MoneyDeltaText`
- `Move Offset` -> `30`
- `Duration` -> `1.2`
- `Money Bump` -> optionnel (vide si non utilise)

## 4.4 ShopMainButtonsUI
Sur `MainMenuBar`:
- Ajoute script `ShopMainButtonsUI`
- `Canvas Group` -> CanvasGroup de `MainMenuBar`
- `Buttons Transition` -> optionnel (souvent vide)
- `Buy Button` -> `BuyButton`
- `Supplies Button` -> `SuppliesButton` (obligatoire pour l’onglet fournitures)
- `Sell Button` -> `SellButton`
- `Back Button` -> `BackButton`

## 4.5 ShopUpgradeUI
Sur `UpgradeScreen`:
- Ajoute script `ShopUpgradeUI`
- `Canvas Group` -> CanvasGroup de `UpgradeScreen`
- `Shop Transition` -> optionnel
- `Back Button` -> `UpgradeBackButton`
- `Hull Button` -> `HullButton`
- `Flood Button` -> `FloodButton`
- `Artillery Button` -> `ArtilleryButton`
- `Maneuvering Button` -> `ManeuveringButton`
- `Fire Button` -> `FireButton`
- `Cargo Button` -> `CargoButton`
- `Available Color` -> blanc
- `Unavailable Color` -> blanc alpha 0.35

## 4.6 ShopUpgradeBoxUI
Sur `UpgradeDetailPanel`:
- Ajoute script `ShopUpgradeBoxUI`
- `Canvas Group` -> CanvasGroup de `UpgradeDetailPanel`
- `Buy Button` -> `UpgradeBuyButton`
- `Name Text` -> `NameText`
- `Description Text` -> `DescriptionText`
- `Cost Text` -> `CostText`
- `Background` -> Image de `UpgradeDetailPanel`

## 4.7 ShopSellUI
Sur `SellScreen`:
- Ajoute script `ShopSellUI`
- `Canvas Group` -> CanvasGroup de `SellScreen`
- `Buttons Transition` -> optionnel
- `Back Button` -> `SellBackButton`
- `Sell Button` -> `SellConfirmButton`
- `Prefab` -> `ShopSellItemUI.prefab`
- `Content Parent` -> `SellScrollView/Viewport/Content` (RectTransform)
- `Treasure Database` -> ton asset `SO_TreasureDatabase`

## 4.8 ShopSuppliesUI
Sur le GameObject `SuppliesScreen` (racine du panneau fournitures) :

| Champ Inspector | Quoi assigner |
|-----------------|---------------|
| **Canvas Group** | `Canvas Group` de `SuppliesScreen` |
| **Supplies Transition** | Optionnel : `DirectionalTransition`. Sinon vide. |
| **Back Button** | `SuppliesBackButton` |
| **Cannonball Button** | Bouton d’achat boulets |
| **Plank Button** | Bouton d’achat planches |
| **Water Button** | Bouton d’achat eau |
| **Cannonball Label** | TMP ligne boulets (texte mis a jour : `Boulets +10 — 150 or`) |
| **Plank Label** | TMP ligne planches |
| **Water Label** | TMP ligne eau |

Sans les 3 labels assignes, les clics achètent encore, mais le libellé prix/quantite ne se met pas a jour.

---

## 5) Script principal Shop (LE PLUS IMPORTANT)

1. Dans `ShopPanel`, cree un Empty:
   - nom: `ShopRoot`
2. Ajoute script `Shop`
3. Remplis TOUS les champs:

### Shop Data
- `Shop Data` -> ton asset `ShopSO` (ex `Shop_Palos`)
- `Treasure Database` -> le meme `SO_TreasureDatabase` que `ShopSellUI`

### UI References
- `Shop UI Manager` -> objet qui porte `ShopUIManager` (souvent `ShopPanel` ou manager externe)
- `Shop General UI` -> composant `ShopGeneralUI` (sur `GeneralVisuals`)
- `Shop Text UI` -> composant `ShopTextUI` (sur `DialogueBar`)
- `Shop Upgrade UI` -> composant `ShopUpgradeUI` (sur `UpgradeScreen`)
- `Shop Main Buttons UI` -> composant `ShopMainButtonsUI` (sur `MainMenuBar`)
- `Shop Upgrade Box UI` -> composant `ShopUpgradeBoxUI` (sur `UpgradeDetailPanel`)
- `Shop Sell UI` -> composant `ShopSellUI` (sur `SellScreen`)
- `Shop Supplies UI` -> composant `ShopSuppliesUI` (sur `SuppliesScreen`)

### Colours
- `Default Upgrade Color` -> couleur de base (ex gris bleu)
- `Stat Button Colors` -> optionnel (peut rester vide au debut)

### SFX
- `Purchase SFX` -> optionnel
- `No Money SFX` -> optionnel

---

## 6) ShopUIManager (ouvrir / fermer panneau)

Sur un objet manager (par exemple `ShopPanel` lui-meme):
- Ajoute script `ShopUIManager`
- `Shop Panel` -> `ShopPanel`
- `Open Shop Button` -> bouton monde qui ouvre la boutique (optionnel, mais recommande)
- `Vendor UI` -> ton composant `VendorUI` (si utilise)
- `Dialogue UI` -> ton composant `DialogueUI` (si utilise)

Le `Quit()` de `Shop` ferme maintenant le panneau via `ShopUIManager.CloseShop()` (et ne quitte plus le jeu).

---

## 7) Configurer le ShopSO (indispensable)

1. Cree l'asset via `Create > Shop > Shop Data`.
2. Place-le dans `Assets/Resources/ShopSO`.
3. Remplis:
- `Town`
- `Background`
- `Salesman`
- `Welcome Message` (au moins 1 ligne)
- `Buy Message` (au moins 1)
- `Sell Message` (au moins 1)
- `Thank You Message` (au moins 1)
- `No Money Message` (au moins 1)
- `Exit Message` (au moins 1)
- `Shop Items` (au moins 1 entree par stat que tu veux upgradable)

Exemple de `Shop Items` minimum:
- `Hull` level 3
- `FloodControl` level 3
- `Artillery` level 3
- `Maneuvering` level 3
- `FireControl` level 3
- `Cargo` level 3

### 7bis Fournitures (`Resource Offers`)
Pour le panneau `ShopSuppliesUI` :

- **`Buy Supplies Message`** (optionnel) : phrases quand on ouvre **Fournitures**. Si vide, le jeu utilise **`Buy Message`**.
- **`Resource Offers`** : ajoute **3 lignes** (une par type) :
  - `Resource Type` : `Cannonball`, `Plank`, ou `Water Bucket`
  - `Amount Per Purchase` : quantite ajoutee au stock (ex. `10`)
  - `Price Gold` : prix en or. Mets **`0`** pour **desactiver** ce produit (bouton grise).

Si une ressource n’a pas de ligne dans la liste, le jeu utilise un **defaut** (voir `ShopSO.GetOfferOrDefault` dans le code : typiquement 10 unites pour 100 or).

---

## 8) Bouton d'ouverture de boutique (dans le monde)

Sur ton bouton 3D/UI qui ouvre la boutique:
1. Event OnClick
2. Glisse l'objet avec `ShopUIManager`
3. Choisis fonction `ShopUIManager.OpenShop()`

Optionnel (si onglets perso):
- bouton onglet upgrade -> `Shop.PublicOpenUpgrade()`
- bouton onglet vente -> `Shop.PublicOpenSell()`

---

## 9) Valeurs de RectTransform resumees (copie rapide)

- `ShopPanel`: full screen
- `BackgroundImage`: full screen
- `SalesmanImage`: X=220 Y=20 W=420 H=760 (ancre middle-left)
- `DialogueBar`: anchors (0.02,0.02) -> (0.98,0.22)
- `MoneyHUD`: top-right X=-190 Y=-70 W=320 H=100
- `MainMenuBar`: anchors (0.68,0.35) -> (0.96,0.85)
- `UpgradeScreen`: anchors (0.58,0.20) -> (0.97,0.90)
- `SuppliesScreen`: anchors (0.58,0.20) -> (0.97,0.90) (meme zone que Upgrade / Sell)
- `UpgradeDetailPanel`: anchors (0.03,0.03) -> (0.97,0.30)
- `SellScreen`: anchors (0.58,0.20) -> (0.97,0.90)
- `SellScrollView`: anchors (0.04,0.18) -> (0.96,0.96)

---

## 10) Test final pas a pas

1. Lance Play.
2. Ouvre la boutique (`OpenShop`).
3. Verifie affichage:
   - marchand gauche,
   - or en haut droite,
   - zone dialogue en bas,
   - boutons a droite.
4. Clique **Ameliorations** (buy):
   - l'ecran upgrades doit apparaitre.
5. Clique une stat puis `Acheter`:
   - argent baisse, message merci.
5bis. Retour menu puis clique **Fournitures**:
   - `SuppliesScreen` visible, 3 lignes avec prix; clic **Acheter** sur une ligne deduit l'or et augmente le stock (`ResourceManager`).
6. Clique `Vendre`:
   - liste objets inventaire visible.
7. Selectionne une ligne puis `Vendre`:
   - argent monte, item retire de l'inventaire.
8. Clique `Fermer`:
   - panneau boutique se ferme (ne quitte pas le jeu).

---

## 11) Si quelque chose ne marche pas

- Rien ne s'affiche: `ShopPanel` inactif ou references manquantes dans `Shop`.
- Erreur NullReference: un champ Inspector non assigne.
- Liste de vente vide: inventaire vide ou `SO_TreasureDatabase` pas assigne.
- Boutons stats grises: `Shop Items` trop bas / absents dans `ShopSO`.
- Fermeture ne marche pas: `Shop.Shop UI Manager` non assigne.

---

Si tu veux, je peux te faire ensuite une **version "checklist a cocher"** (ultra courte) que tu suis en parallele pendant que tu configures Unity.
# Guide pas à pas — interface boutique (`Shop`) pour débutant total

Ce guide décrit **tous les réglages** dans l’éditeur Unity : hiérarchie d’objets, composants à ajouter, **chaque champ** de l’Inspecteur, et l’ordre des tests. Les scripts **existent déjà** dans le projet (`Assets/_/Scripts/Shop/` etc.) : vous **n’avez pas à coller** le code des classes principales ; vous **ajoutez les composants** sur des GameObjects et vous **remplissez les références**.

---

## 0. Ce que fait le système

- **`Shop`** : cerveau du magasin (achat de stats bateau, vente de trésors, textes du marchand).
- **`ShopMainButtonsUI`** : écran d’accueil avec **Acheter** (ouvre les améliorations), **Vendre** (ouvre la liste), **Retour**.
- **Important** : le bouton **Retour** (`backButton` dans `ShopMainButtonsUI`) est câblé dans **`Shop`** sur **`Quit()`** : en **Play**, cela **quitte le jeu** (build) ou **arrête le Play** (éditeur), après un message et un délai de 2 secondes. Ce n’est **pas** un simple « fermer le panneau ». Pour un bouton « Fermer la boutique » sans quitter, il faudrait un autre script ou modifier `Shop` (hors scope de ce guide).

---

## 1. Prérequis dans Unity

1. Ouvrez votre **scène** où la boutique doit apparaître (ou créez une scène de test).
2. Vérifiez que le projet compile (**Console** sans erreur rouge).
3. Installez / utilisez **TextMeshPro** si demandé (fenêtre import TMP la première fois que vous ajoutez un `TextMeshPro`).

---

## 2. Données ScriptableObject du magasin (`ShopSO`)

1. Dans le **Project**, créez un dossier si besoin : `Assets/Resources/ShopSO` (le chemin **`Resources/ShopSO`** est important : `ShopUtils` charge avec `Resources.LoadAll<ShopSO>("ShopSO")`).
2. Clic droit → **Create → Shop → Shop Data**.
3. Nommez l’asset (ex. `Shop_Palos`).
4. Dans l’**Inspecteur**, remplissez **tous** les champs utiles :

| Champ | Rôle |
|--------|------|
| **Town** | Ville (`Palos` ou `Canaries`) — doit correspondre à `GameState.CurrentTown` en jeu. |
| **Background** | Sprite du fond (Image plein écran ou zone). |
| **Salesman** | Sprite du marchand. |
| **First Time Message** | Texte (usage éventuel hors `Shop.cs` actuel). |
| **Welcome Message** | Liste de phrases : accueil (une est tirée au hasard). |
| **Talk Message** | Idem (si utilisé ailleurs). |
| **Buy Message** | Phrases quand on ouvre l’écran d’**amélioration** (stats). |
| **Sell Message** | Phrases quand on ouvre la **vente**. |
| **Thank You Message** | Après achat de stat **ou** après vente réussie. |
| **No Money Message** | Si pas assez d’or pour un achat. |
| **Exit Message** | Avant de quitter via le bouton Retour (`Quit`). |
| **Shop Items** | Liste : pour chaque ligne, **Level** = niveau **maximum** autorisé dans ce magasin pour cette stat, **Stat Type** = `Hull`, `FloodControl`, etc. |

5. Répétez pour une autre ville si besoin (un asset par `Town`).

---

## 3. Base d’UI : Canvas

1. **Hierarchy** → Clic droit → **UI → Canvas** (Unity crée souvent un **EventSystem** automatiquement ; gardez-le).
2. Sur le **Canvas** :
   - **Render Mode** : *Screen Space - Overlay* (classique) ou *Camera* selon votre projet.
   - **Canvas Scaler** : *Scale With Screen Size* est courant ; référence 1920×1080 si vous suivez une maquette fixe.
3. Créez un **GameObject** vide enfant du Canvas : nommez-le **`ShopPanel`**. C’est le conteneur que vous activerez/désactiverez pour afficher la boutique (souvent relié à `ShopUIManager.shopPanel`).

---

## 4. Hiérarchie recommandée (à reproduire)

Tout peut être renommé, mais gardez **une logique claire** pour les références.

```
Canvas
└── ShopPanel
    ├── ShopRoot                    ← GameObject avec le script Shop.cs
    ├── GeneralVisuals              ← ShopGeneralUI (fond + marchand)
    ├── DialogueBar                 ← ShopTextUI (texte du marchand)
    ├── MoneyHUD                    ← ShopMoneyUI (or en haut à droite, etc.)
    ├── MainMenuBar                 ← ShopMainButtonsUI (Ameliorations / Fournitures / Vendre / Fermer)
    ├── UpgradeScreen               ← ShopUpgradeUI (6 boutons stats + Retour)
    │   └── UpgradeDetailPanel      ← ShopUpgradeBoxUI (nom, description, coût, Acheter)
    ├── SuppliesScreen              ← ShopSuppliesUI (boulets / planches / eau + Retour)
    └── SellScreen                  ← ShopSellUI (liste + Retour + Vendre)
        └── Scroll View
            └── Viewport
                └── Content         ← RectTransform parent des lignes (contentParent)
```

- **`ShopGeneralUI`**, **`ShopTextUI`**, **`ShopMoneyUI`** peuvent être des frères de **`ShopRoot`** : tant que les champs du script **`Shop`** pointent vers les bons composants, la hiérarchie exacte importe peu.

---

## 5. Créer chaque bloc et remplir les champs

Pour **chaque** script ci‑dessous : sélectionnez le GameObject → **Add Component** → tapez le nom de la classe.

### 5.1 `ShopGeneralUI`

**GameObject** : `GeneralVisuals` (ou équivalent).

| Champ Inspecteur | Quoi glisser / valeur |
|------------------|------------------------|
| **Background** | Un **Image** (fond). |
| **Salesman** | Un **Image** (personnage). |

Les sprites viennent du **`ShopSO`** au runtime via `SetShopData` (pas besoin de les mettre à la main sur les Images pour le flux normal).

---

### 5.2 `ShopTextUI`

**GameObject** : zone de texte du marchand (souvent en bas).

| Champ | Détail |
|--------|--------|
| **Text** | Composant **TextMeshPro - Text (UI)**. |
| **Tween Scale Bump** | Optionnel : composant **`TweenScaleBump`** sur le même objet ou un enfant, pour animer le texte quand il change. Peut rester **vide** (aucune animation). |

---

### 5.3 `ShopMoneyUI`

**GameObject** : HUD or (ex. coin haut droit).

| Champ | Détail |
|--------|--------|
| **Money Text** | **TMP_Text** : solde actuel (formaté avec séparateurs dans le code). |
| **Remove Money Text** | **TMP_Text** : texte flottant +/- (caché au départ par code). |
| **Move Offset** | Déplacement vertical du texte +/- (défaut 30). |
| **Duration** | Durée de l’animation (défaut 1,2 s). |
| **Money Bump** | Optionnel : **`TweenScaleBump`** sur le texte du solde. |

Nécessite **DOTween** (déjà utilisé dans le projet).

---

### 5.4 `ShopMainButtonsUI`

**GameObject** : barre avec **4 boutons** UI.

| Champ | Détail |
|--------|--------|
| **Canvas Group** | Sur ce panneau ou un parent direct : composant **Canvas Group** (obligatoire pour Show/Hide). |
| **Buttons Transition** | Optionnel : **`DirectionalTransition`** (sur le même objet ou un enfant). Sinon laissez **vide**. |
| **Buy Button** | **Button** : « Améliorations » / « Compétences » (ouvre les stats bateau). |
| **Supplies Button** | **Button** : « Fournitures » (ouvre `ShopSuppliesUI`). |
| **Sell Button** | **Button** : « Vendre ». |
| **Back Button** | **Button** : « Fermer » — ferme la boutique via `Shop` + `ShopUIManager.CloseShop()` (ne quitte plus le jeu par défaut). |

---

### 5.5 `ShopUpgradeUI`

**GameObject** : panneau des **6 stats** + **Retour** (caché au départ par `Shop`).

| Champ | Détail |
|--------|--------|
| **Canvas Group** | **Obligatoire.** |
| **Shop Transition** | Optionnel : **`DirectionalTransition`**. Sinon vide. |
| **Back Button** | **Button** : retour à l’accueil boutique (`CloseShop`). |
| **Hull / Flood / Artillery / Maneuvering / Fire / Cargo Button** | **6 × Button** — un par `BoatStatType` (ordre imposé par le script). |
| **Available Color** | Couleur des boutons **achetables** (défaut blanc). |
| **Unavailable Color** | Couleur quand le niveau max du magasin est atteint (défaut blanc semi-transparent). |

---

### 5.6 `ShopUpgradeBoxUI`

**GameObject** : encart détail (nom, description, prix, bouton confirmer).

| Champ | Détail |
|--------|--------|
| **Canvas Group** | **Obligatoire.** |
| **Buy Button** | **Button** : confirme l’achat de la stat sélectionnée. |
| **Name Text** | **TMP_Text** |
| **Description Text** | **TMP_Text** |
| **Cost Text** | **TMP_Text** (nombre formaté). |
| **Background** | **Image** (couleur de fond modifiée par niveau). |

---

### 5.7 Prefab ligne de vente : `ShopSellItemUI`

1. Créez un **GameObject** avec **Image** + **Button** + **TMP** pour quantité et prix + **Image** pour surbrillance de sélection.
2. Ajoutez le composant **`ShopSellItemUI`**.
3. Remplissez :

| Champ | Détail |
|--------|--------|
| **Button** | Le bouton cliquable de la ligne. |
| **Image** | Icône du trésor. |
| **Quantity Text** | **TMP_Text** |
| **Price Text** | **TMP_Text** |
| **Selection Highlight** | **Image** (désactivée par défaut ; `Select()` / `Unselect()` l’activent). |

4. Glissez l’objet dans le dossier **Project** pour en faire un **prefab** (ex. `ShopSellItemUI.prefab`). **Ce prefab** sera assigné dans `ShopSellUI` → **Prefab**.

---

### 5.8 `ShopSellUI`

**GameObject** : écran liste + **Retour** + **Vendre**.

| Champ | Détail |
|--------|--------|
| **Canvas Group** | **Obligatoire.** |
| **Buttons Transition** | Optionnel : **`DirectionalTransition`**. |
| **Back Button** | **Button** : ferme la vente, revient à l’accueil. |
| **Sell Button** | **Button** : vend la **ligne sélectionnée** (toute la quantité affichée pour cet id). |
| **Prefab** | Le **prefab** `ShopSellItemUI`. |
| **Content Parent** | **RectTransform** du **Content** du Scroll View (parent des lignes instanciées). |
| **Treasure Database** | Asset **`SO_TreasureDatabase`** (même base que pour le calcul d’or côté `Shop`). |

---

### 5.9 `Shop` (sur `ShopRoot`)

| Section | Champs |
|---------|--------|
| **Shop Data** | **Shop Data** : votre **`ShopSO`** (ou laissez vide : au runtime `InitializeDictionaries` peut charger via `ShopUtils.GetShop(GameState.CurrentTown)` si `shopData` est null). |
| **Treasure Database** | **`SO_TreasureDatabase`** : **le même** que sur `ShopSellUI` (pour créditer l’or et retirer l’item après vente). |
| **UI References** | **Shop General UI**, **Shop Text UI**, **Shop Upgrade UI**, **Shop Main Buttons UI**, **Shop Upgrade Box UI**, **Shop Sell UI** : glissez les GameObjects qui portent chaque script. |
| **Colours** | **Default Upgrade Color** : couleur de repli pour l’encart détail. |
| **Stat Button Colors** | Liste optionnelle : **Level** + **Colour** pour teinter l’encart selon le niveau. |
| **SFX** | **Purchase SFX** / **No Money SFX** : clips audio optionnels (nécessite `SFXManager` en scène). |

Méthodes **publiques** utiles pour des **boutons UI** ou **onglets** (sans écrire de code) :

- **`PublicOpenUpgrade()`** — même effet que le bouton « Acheter » du menu principal.
- **`PublicOpenSell()`** — même effet que « Vendre ».

Dans l’**Inspecteur** du bouton → **On Click ()** → glissez le GameObject qui a **`Shop`** → choisissez **`Shop → PublicOpenUpgrade`** ou **`PublicOpenSell`**.

---

## 6. État initial (visibilité)

Au **`Start`**, `Shop` :

- masque **Upgrade** et **Sell** (avec `Hide(true)` où applicable) ;
- affiche **Main Buttons** ;
- applique fond + marchand depuis **`ShopSO`**.

Assurez-vous que les **Canvas Group** des écrans cachés ont **alpha = 0** ou sont bien désactivés comme prévu après le premier frame (le script force l’état au démarrage).

---

## 7. `ShopUIManager` (ouverture de la boutique + séquence)

Sur un GameObject (souvent persistant ou dans la scène monde) :

| Champ | Détail |
|--------|--------|
| **Shop Panel** | Le **GameObject** `ShopPanel` (ou racine UI boutique) — `SetActive(true/false)`. |
| **Open Shop Button** | Bouton qui ouvre la boutique — sera **désactivé** quand la boutique s’ouvre. |
| **Vendor UI** | Référence **`VendorUI`** (animation du marchand). |
| **Dialogue UI** | Référence **`DialogueUI`** (texte d’accueil typewriter). |

**`OpenShop()`** : active le panneau, lance une **coroutine** : pause → `vendorUI.ShowVendor()` → pause → `dialogueUI.ShowDialogue("...")`.  
Cela **ne remplace pas** la logique interne de **`Shop`** : le panneau doit contenir le **`Shop`** et les sous-UI remplis comme ci-dessus.

---

## 8. `ShopTabsManager` (`ShopTabManager.cs`) — optionnel

Script séparé : **montre / cache** trois pages (`buyPage`, `sellPage`, `skillsPage`).  
**Il n’est pas branché automatiquement** à `Shop`. Deux approches :

- **Simple** : n’utilisez **que** `ShopMainButtonsUI` pour Améliorations / Fournitures / Vendre / Fermer.
- **Avec onglets** : créez trois zones (GameObjects) et assignez-les à **Buy / Sell / Skills Page**. Utilisez les boutons d’onglets pour appeler **`ShowBuy`**, **`ShowSell`**, **`ShowSkills`**, **et** si vous voulez le même comportement que la boutique : sur le bouton onglet « achat stats », appelez aussi **`Shop.PublicOpenUpgrade()`** ; onglet vente → **`PublicOpenSell()`**. Adaptez la visibilité pour ne pas dupliquer des écrans contradictoires.

---

## 9. Tests rapides

1. **Play** : le **Canvas** / **ShopPanel** doit être actif ou ouvert via votre flux (bouton qui appelle `ShopUIManager.OpenShop`).
2. **Acheter** : menu principal → **Acheter** → choisir une stat → **Acheter** dans l’encart → l’or baisse, la stat augmente (si assez d’or).
3. **Pas d’argent** : message **No Money** + son optionnel.
4. **Vendre** : avoir des trésors dans l’inventaire (ex. script **`____ShopTesting`** en scène de test uniquement) → **Vendre** → sélectionner une ligne → **Vendre** → or augmente, ligne disparaît ou quantité mise à jour.
5. **Fermer** (menu principal) : message de sortie puis fermeture du panneau boutique (via `ShopUIManager`), sans quitter le jeu.

---

## 10. Dépannage

| Problème | Piste |
|----------|--------|
| Images fond / marchand vides | **`ShopSO`** non assigné ou pas dans **`Resources/ShopSO`** pour la bonne ville. |
| Boutons stats tous grisés | **`Shop Items`** dans le `ShopSO` ne couvre pas les stats ou niveaux max déjà atteints. |
| Liste de vente vide | Pas de trésors dans **`InventoryManager`** ; ou id inconnu dans **`SO_TreasureDatabase`**. |
| Vente sans effet | Vérifiez que **`Shop`** a le champ **`Treasure Database`** rempli (même asset que **`ShopSellUI`**). |
| Erreur TMP / Canvas | **EventSystem** présent ; références **TMP** non manquantes. |

---

## 11. Fichiers de scripts (référence)

Vous **ne copiez pas** le code ici pour jouer : les fichiers source sont déjà dans le projet, notamment :

- `Shop.cs`, `ShopSO.cs`, `ShopGeneralUI.cs`, `ShopTextUI.cs`, `ShopMainButtonsUI.cs`, `ShopUpgradeUI.cs`, `ShopUpgradeBoxUI.cs`, `ShopSellUI.cs`, `ShopSellItemUI.cs`, `ShopMoneyUI.cs`, `Money.cs`
- `ShopUIManager.cs`, `VendorUI.cs`, `DialogueUI.cs`, `ShopTabManager.cs` (classe `ShopTabsManager`)

Pour une vue d’ensemble des rôles : voir aussi **`Shop.md`** dans le même dossier.

---

*Dernière mise à jour : guide aligné sur les champs sérialisés des scripts et sur le branchement vente / `StartCoroutine` / API publique d’ouverture.*
