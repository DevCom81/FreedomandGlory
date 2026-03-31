# Documentation — `Assets/_/Scripts/Shop`

Ce dossier regroupe la logique du **magasin** (achat de stats de bateau avec de l’or, vente de trésors) et des **composants UI** associés. Le cœur métier est `Shop.cs` ; les autres scripts sont surtout de la présentation, des données ou des utilitaires.

---

## Vue d’ensemble du flux

1. **`ShopSO`** décrit un magasin (ville, visuels, textes, plafonds de niveaux par stat).
2. **`Shop`** orchestre l’ouverture des écrans Achat / Vente, les achats (`Money` + `BoatStatsManager`) et les messages.
3. **`ShopMainButtonsUI`** : écran d’accueil (Acheter / Vendre / Quitter).
4. **`ShopUpgradeUI`** : grille des stats du bateau (boutons Hull, Cargo, etc.).
5. **`ShopUpgradeBoxUI`** : panneau de détail + confirmation d’achat pour la stat sélectionnée.
6. **`ShopSellUI` / `ShopSellItemUI`** : liste d’objets vendables et sélection d’un item.
7. **`Money`** : solde global et événements pour l’UI argent.

Un autre flux possible dans le projet est **`ShopUIManager`** + **`VendorUI`** + **`DialogueUI`** : ouverture du panneau boutique avec apparition du vendeur et ligne de dialogue d’accueil (séquence temporisée). Ce flux est **indépendant** de `Shop.cs` sauf si tu les relies dans la scène.

---

## Scripts que tu connais déjà (rappel court)

| Fichier | Rôle |
|--------|------|
| `ShopUIManager.cs` | Ouvre le panneau boutique, masque le bouton d’ouverture, enchaîne après délais l’affichage du vendeur puis un texte de dialogue d’accueil. |
| `VendorUI.cs` | Fade-in du vendeur via `CanvasGroup` (alpha 0 → 1 sur `fadeDuration`). |
| `DialogueUI.cs` | Affiche du texte dans un `TMP` avec effet frappe caractère par caractère (`typingSpeed`). |
| `ShopTabManager.cs` | **Classe `ShopTabsManager`** : active/désactive trois pages (`buyPage`, `sellPage`, `skillsPage`) selon l’onglet choisi. |

---

## Données et utilitaires

### `ShopSO.cs`

- **ScriptableObject** créé via *Create → Shop → Shop Data*.
- Contient : `town` (`Town` : Palos, Canaries), sprites `background` / `salesman`, listes de messages (welcome, buy, sell, thank you, no money, exit, etc.), et `shopItems` : pour chaque entrée, un **plafond de niveau** par `BoatStatType` (ce que le magasin autorise comme niveau max pour cette stat).
- **`ShopUtils`** : charge tous les `ShopSO` depuis `Resources/ShopSO` et expose `GetShop(Town)` pour récupérer le magasin de la ville courante.

### `Money.cs`

- Classe **statique** : solde d’or (`initialMoney` = 3000 au premier accès).
- **`GetMoney()`**, **`AddMoney(int)`**, **`TryRemoveMoney(int)`** (retourne `false` si pas assez et déclenche `OnTransactionFailed`).
- **`OnMoneyChanged(int newTotal, int delta)`** : notifie l’UI (total + variation).
- Utilisé par `Shop` pour payer les upgrades et par `ShopMoneyUI` pour l’affichage.

---

## Orchestration du magasin (achat / vente)

### `Shop.cs`

- **Contrôleur principal** du magasin basé sur `ShopSO`.
- Au **Start** : initialise les plafonds par stat depuis `shopData`, affiche fond + vendeur via `ShopGeneralUI`, message d’accueil via `ShopTextUI`, masque upgrade/sell, affiche les boutons principaux.
- **Achat** : `ShopUpgradeUI` envoie la stat choisie → `ShopUpgradeBoxUI` affiche nom / description / coût (`BoatStatsUtils`) → clic Acheter → `Money.TryRemoveMoney` puis `BoatStatsManager.Upgrade`.
- **Grisage des boutons** : `RefreshButtons` compare niveaux actuels vs max autorisés par le `ShopSO`.
- **Vente** : ouvre `ShopSellUI` avec l’inventaire joueur (les événements de vente effective peuvent être branchés ailleurs ; `ShopSellUI` expose `OnSellButtonClicked`).
- **Quit** : message de sortie puis quitte l’application (build) ou arrête le play mode (éditeur) après 2 s.

### `ShopGeneralUI.cs`

- Assigne les sprites **fond** et **marchand** (`Image`) à partir du `ShopSO` (`SetShopData`).

### `ShopMainButtonsUI.cs`

- Trois boutons : **Acheter**, **Vendre**, **Retour / Quit** (selon câblage), avec transitions optionnelles `DirectionalTransition`.
- Expose des **événements** consommés par `Shop`.

### `ShopTextUI.cs`

- Affiche les **messages** du marchand dans un `TMP_Text` (bienvenue, achat, pas d’argent, etc.).
- Optionnel : `TweenScaleBump` sur le texte à chaque changement de message.
- Méthodes : `SetText`, `ClearText`.

### `ShopUpgradeUI.cs`

- Panneau d’**achat des stats bateau** : 6 boutons (`Hull`, `FloodControl`, `Artillery`, `Maneuvering`, `FireControl`, `Cargo`), bouton retour.
- **`SetAvailableButtons`** : pour chaque stat, compare le niveau max du shop au niveau actuel du joueur ; si le joueur est **sous** le plafond, le bouton est cliquable et coloré « disponible », sinon grisé et non interactif.
- Gère visibilité / transitions du canvas.

### `ShopUpgradeBoxUI.cs`

- **Détail d’une stat** sélectionnée : nom, description, coût formaté (`N0`), couleur de fond selon le niveau.
- Bouton d’**achat** qui déclenche `OnBuyClicked` (raccordé à `Shop.ConfirmPurchase`).

### `ShopSellUI.cs`

- UI de **vente** : scroll list d’items à partir de l’`Inventory` du joueur.
- Pour chaque `InventoryItem`, résout un **`SO_Treasure`** via `SO_TreasureDatabase` ; instancie des **`ShopSellItemUI`** (icône, quantité, prix de vente).
- Sélection d’une ligne → active le bouton **Vendre** ; clic Vendre → `OnSellButtonClicked` avec l’`InventoryItem` (à ce stade le script ne retire pas lui-même l’item ni n’ajoute l’or — c’est le code qui s’abonne à l’événement qui doit le faire).
- **Note** : le handler du bouton Vendre utilise `selectedItemUI` puis le met à `null` avant de lire le dictionnaire — à vérifier si la vente est censée fonctionner (risque de logique à corriger côté projet).

### `ShopSellItemUI.cs`

- **Une ligne** de l’inventaire à vendre : bouton, icône, quantité, prix affiché, surbrillance de sélection.
- Événement `OnItemSelected` vers `ShopSellUI`.

### `ShopMoneyUI.cs`

- Affiche le **solde** (`TMP`) et, lors d’un changement avec delta (`Money.OnMoneyChanged`), joue une **animation** DOTween : texte flottant vert/rouge (+/- montant), montée + fade, plus un bump sur le solde.
- **`OnTransactionFailed`** : petit effet visuel sur le texte du solde (rouge + scale) si paiement refusé.

---

## Test / debug

### `____ShopTesting.cs`

- Script de **test** : au `Awake`, fixe la ville via `GameState.SetCurrentTown(town)` et ajoute des items d’inventaire pour essayer la vente en boutique.
- Préfixe `____` : typiquement à désactiver ou retirer en production.

---

## Fichiers du dossier (liste)

| Fichier | Rôle résumé |
|---------|-------------|
| `Shop.cs` | Logique centrale achat stats + navigation UI magasin |
| `ShopSO.cs` | Données du magasin + `ShopUtils.GetShop` |
| `ShopGeneralUI.cs` | Fond + sprite vendeur |
| `ShopMainButtonsUI.cs` | Boutons Accueil Acheter/Vendre/Quitter |
| `ShopTextUI.cs` | Texte des messages marchand |
| `ShopUpgradeUI.cs` | Boutons des 6 stats bateau + dispo |
| `ShopUpgradeBoxUI.cs` | Détail + bouton confirmer achat |
| `ShopSellUI.cs` | Liste vente trésors |
| `ShopSellItemUI.cs` | Ligne d’item à vendre |
| `ShopMoneyUI.cs` | Affichage or + feedback achat/échec |
| `Money.cs` | Solde global et API or |
| `ShopUIManager.cs` | Ouverture panel + séquence vendeur + dialogue |
| `VendorUI.cs` | Fade-in vendeur |
| `DialogueUI.cs` | Texte typewriter |
| `ShopTabManager.cs` | Classe `ShopTabsManager` : onglets buy/sell/skills |
| `____ShopTesting.cs` | Remplissage inventaire / ville pour tests |

---

## Dépendances externes notables

- **`BoatStatsManager` / `BoatStatsUtils`** : niveaux et coûts des stats bateau.
- **`InventoryManager` / `Inventory` / `SO_TreasureDatabase`** : vente.
- **`SFXManager`** : sons achat / pas d’argent dans `Shop`.
- **DOTween** (`ShopMoneyUI`), **Demigiant** transitions éventuelles sur les UI shop.
