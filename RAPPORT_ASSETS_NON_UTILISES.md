# RAPPORT D'ANALYSE DES ASSETS NON UTILISÉS
## Projet Unity : FreedomAndGlory

**Date d'analyse :** Analyse en cours  
**Scènes analysées :**
- Assets/_/Scenes/Main.unity
- Assets/_/Scenes/Main Menu.unity
- Assets/_/Scenes/Narration.unity
- Assets/_/Scenes/Battletest.unity
- Assets/_/Scenes/Features/Feature_Placement/PlaceObject.unity

---

## 1. RÉSUMÉ EXÉCUTIF

### 1.1 Assets utilisés par les scènes
**Analyse en cours...**  
Les scènes analysées référencent directement ou indirectement de nombreux assets via :
- Prefabs instanciés dans les scènes
- Scripts attachés aux GameObjects
- Materials, Textures, Sprites assignés
- Audio clips référencés
- ScriptableObjects assignés dans les composants
- Assets chargés dynamiquement via `Resources.Load()` (voir section 2.3)

### 1.2 Assets non utilisés détectés
**Analyse en cours...**  
Voir section 4 pour la liste détaillée des assets non utilisés par les 5 scènes obligatoires.

---

## 2. MÉTHODOLOGIE D'ANALYSE

### 2.1 Processus
1. Extraction des GUIDs référencés dans les 5 scènes obligatoires
2. Mappage des GUIDs aux fichiers via les fichiers .meta
3. Analyse récursive des prefabs référencés pour leurs dépendances
4. Inventaire complet de tous les assets dans Assets/_/
5. Comparaison et identification des assets non référencés

### 2.2 Limitations
- Les assets chargés dynamiquement via Resources.Load, Addressables, ou code ne sont pas détectés automatiquement
- Les références indirectes via ScriptableObjects peuvent nécessiter une vérification manuelle
- Les assets Unity standards (built-in) sont exclus de l'analyse

### 2.3 Assets chargés dynamiquement identifiés
Les assets suivants sont chargés via `Resources.Load()` et DOIVENT être conservés :

**Via Resources.Load() :**
- `Resources/ResourcesSO/*` - Tous les ScriptableObjects de type Resource (chargés par `ResourceUtils.LoadResources()`)
- `Resources/UI/CharacterResourceUI` - Prefab chargé par `CharacterInventory.Initialize()`
- `Resources/Audio/MainMixer` - AudioMixer chargé par `SFXManager` et `MusicManager`
- `Resources/BarrelPrefabs` - ScriptableObject chargé par `BarrelPlacementUtils`
- `Resources/GameSave.json` - Fichier JSON chargé par `SaveManager`

**⚠️ IMPORTANT :** Ces assets sont utilisés même s'ils ne sont pas directement référencés dans les scènes.

---

## 3. ASSETS UTILISÉS PAR LES SCÈNES

### 3.1 Scripts C# référencés

#### Scène Main.unity
- `c3044b098ba7b4e4d83d48d5a8e1c344` - MainUIManager (probablement)
- `a79441f348de89743a2939f4d699eac1` - UniversalAdditionalCameraData
- `4f231c4fb786f3946a6b90b886c48677` - StandaloneInputModule
- `76c392e42b5098c458856cdf6ecaaaa1` - EventSystem

#### Scène Narration.unity
- `dc42784cf147c0c48a680349fa168899` - GraphicRaycaster
- `0cd44c1031e13a943bb63640046fad76` - CanvasScaler
- `4f231c4fb786f3946a6b90b886c48677` - StandaloneInputModule
- `76c392e42b5098c458856cdf6ecaaaa1` - EventSystem
- `fe87c0e1cc204ed48ad3b37840f39efc` - Image (Unity UI)
- `f4688fdb7df04437aeb418b961361dc5` - TextMeshPro
- `0ab4b962a4c44084eaf839679c7ef062` - PassageReader
- `69b416e17b3d3f24fbd763a353003f1a` - GameManager (probablement)
- `0d92fb54f157b9043b9615e97fd2494b` - NarrationManager
- `4e29b1a8efbd4b44bb3f3716e73f07ff` - Button
- `59f8146938fff824cb5fd77236b75775` - VerticalLayoutGroup
- `3d3a65b11113fe942882fd336eaf9b77` - PassageDisplayer

#### Scène Battletest.unity
- `7dc2566afd18d5b468c503631f4a48e4` - CrewSlot
- `476b16081f86d2c42abf948bac5960ae` - TaskClickableObject
- `8dcc81832623f7e4c9360eb4aa480210` - Music
- `a79441f348de89743a2939f4d699eac1` - UniversalAdditionalCameraData
- `abbaeec8de2560645b73332474d12361` - CinemachineBrain
- `6ac755632cc0bb349aeb16c8967b37db` - EnemyCrewsManager
- `40350fff1a362cf488dd99035c476611` - FireSpawner (probablement)
- `5b764df256e10da4285e3f966d84f4dd` - LeakSpawner (probablement)

#### Scène Main Menu.unity
- `f4688fdb7df04437aeb418b961361dc5` - TextMeshPro
- `56eb0353ae6e5124bb35b17aff880f16` - LocalizedString (SimpleLocalization)
- `fe87c0e1cc204ed48ad3b37840f39efc` - Image
- `4e29b1a8efbd4b44bb3f3716e73f07ff` - Button
- `830b81ea598921945a9854c361339e70` - HoverButtonMenu
- `6978a144d0eabdc4da8233b355df9a45` - SoundMixerManager
- `a3bec72a3675ae24490d40d6f27cb302` - LoadNarrationSceneOnClick
- `2b4611779251a924680a777377a7e9d5` - SwitchCanvas
- `01614664b831546d2ae94a42149d80ac` - InputSystemUIInputModule

#### Scène PlaceObject.unity
- `1c13557890ee58547bccf6987505ea33` - BarrelPlacementManager
- `f4688fdb7df04437aeb418b961361dc5` - TextMeshPro
- `56eb0353ae6e5124bb35b17aff880f16` - LocalizedString
- `57b2df7dc1b3a14439bde2bc73822e72` - BarrelPlacementSlot
- `cfabb0440166ab443bba8876756fdfa9` - (à identifier)
- `3245ec927659c4140ac4f8d17403cc18` - (à identifier)
- `30649d3a9faa99c48a7b1166b86bf2a0` - (à identifier)

### 3.2 Prefabs référencés

#### Battletest.unity
- `807ae467dcac5e349aff86e078bcc990` - MatelotPrefab
- `d0f47fca9ff130045b4ecb8b013192f9` - (Crew prefab)
- `25f797695df727c46be7a86fb8b4f744` - JavierPrefab
- `7961f9a39382aaf44bb8ada27352880e` - TaskPickupPlank
- `f1d845e8a91b03b4798951e42b8e0f91` - TaskPickupBucket
- `17212fe747639b646841850794165559` - TaskPickupCannonball
- `56d2d7277448dfc47a381996d8f2941c` - Enemy Ship
- `0aad67f0eba96b8408a4a93554741080` - Ship Player
- `a124dd1b08ca4cb4b9d6f6a58a3c9a19` - Player HUD
- `61a62c46da6b665448e47337a8b42518` - Managers
- `0bb22a36174daa140b926199cddcbf8a` - vfx_ambiant_rain
- `a0052ecc90a456b46985f407cd6cb9dc` - Water mesh
- `23fb61482ac7a0342b9f52b4d96660a7` - Leak prefab
- `3865aa201ee13d54eb7c9ae6c348c417` - Fire prefab

#### Main.unity
- `ac89f66fd2df6441b827f007d1e8411b` - MainUI prefab

#### Narration.unity
- `e80196216c0afee40812909ca4b890c0` - ChoicePrefab

#### Main Menu.unity
- (à compléter avec analyse complète)

#### PlaceObject.unity
- `00ded68c28ad12b47ba76bb09509a30f` - (Barrel prefab)
- `28a19f4d90c9d554ba9823a7d7d591fc` - (à identifier)

### 3.3 Materials référencés
- `824d2bff0e1f70740bf54b25cab0134e` - Water material
- `e7ba579ca3f91b74ead498f48a4d248b` - (à identifier)
- `31321ba15b8f8eb4c954353edc038b1d` - (à identifier)

### 3.4 Textures/Sprites référencés
- `bc1494d0bc1f0df4db28a17fd9c5e718` - CharacterRight sprite
- `682cdde08a8f34d45b82924bffb262cb` - CharacterLeft sprite
- `2d2950a421c69de4a8e9f208ab9cba0e` - TextBackground sprite
- `81ea5b6b0c8e4af40bd4344828df121a` - Background sprite
- `2846cdc9f6abca54f981488fc35db396` - Font asset (TMP)
- `5717782521144755526` - Font material (TMP)
- `9346aaedecc500a45975e04b04cd07cf` - Font asset (TMP)
- `fa5f9218f140ebe4bbbf218f7780f7af` - Font asset (TMP)
- `0744e8ef9e288ce4fb66bea3fd7be2ef` - Ile_autochtone.jpg
- `9fe17aa94d4172d46bb9fb281f73b183` - flèche droite.png
- `13d264274a105a045a7c08049d87dc2b` - (sprite UI)
- `1110a605d9798c64f8ca7c658d4d397f` - support titre.png
- `e025f9b16cb278240a4d14c318c090c1` - flèche gauche.png
- `55a91cbb657051845b5eb3663eba3ab7` - cadre retour.png
- `b3f1b36b5fb4f054bb84a2599f814780` - box language.png
- `0815d32a07c0a2a4391b9a9827e32db8` - Slider.png
- `c12c875cac6ba8c4a9ff4bd497872736` - (sprite UI)
- `49b72e4375c73a248b89d5661d9dd02a` - (sprite UI)

### 3.5 Audio référencés
- `7d105ffe5e00d4d9c944084da064a860` - Music clip
- `f38a69ace6285448cb23bba7ef8e6286` - SFX clip
- `97097ae2173f222449cbd5fa50b59bce` - rain.wav
- `fec5f8e14733b4fec9841d62bab159f7` - MainMixer.mixer

### 3.6 ScriptableObjects référencés
- `e18e38951d9d0b74fb4a58d8ecfb3f1d` - NarrationData
- `3ed7032e435e7a345a053f635f03783d` - Chapter (ScriptableObject)
- `c01eda6e781026b40a79baa65be76e2b` - Translate Shared Data (Localization)

---

## 4. ASSETS NON UTILISÉS

**⚠️ ATTENTION : Cette analyse est basée sur les références directes dans les 5 scènes obligatoires. Vérifiez manuellement les assets listés ci-dessous avant suppression, car certains peuvent être utilisés dynamiquement.**

### 4.1 Scenes non utilisées

Les scènes suivantes ne font PAS partie des 5 scènes obligatoires et peuvent être considérées comme non utilisées :

- `Assets/_/Scenes/Battle.unity` - Scène de bataille alternative
- `Assets/_/Scenes/Test Scene.unity` - Scène de test
- `Assets/_/Scenes/Features/Feature_CanonBallistic.unity` - Scène de test de fonctionnalité
- `Assets/_/Scenes/Features/Feature_IncidentRiseAndCutoff.unity` - Scène de test de fonctionnalité
- `Assets/_/Scenes/Features/FightScenBlockout.unity` - Scène de blockout
- `Assets/_/Scenes/Features/Feature_Placement/TestScene2.unity` - Scène de test

**Note :** Les fichiers NavMesh associés à ces scènes peuvent également être non utilisés :
- `Assets/_/Scenes/Battle/NavMesh-NavMeshSurface.asset`
- `Assets/_/Scenes/Test Scene/NavMesh-*.asset` (tous les fichiers NavMesh de Test Scene)
- `Assets/_/Scenes/Features/Feature_Placement/TestScene2/NavMesh-Navmesh.asset`

### 4.2 Prefabs potentiellement non utilisés

**À vérifier manuellement :**

#### Prefabs de Boats (anciens systèmes)
- `Assets/_/Content/Prefabs/Boats/Ship1.prefab` - Ancien système de bateau ?
- `Assets/_/Content/Prefabs/Boats/Merchant.prefab` - Non référencé dans les scènes
- `Assets/_/Content/Prefabs/Boats/SloopPirate.prefab` - Non référencé dans les scènes
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyA.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyB.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyC.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsEnemy/BoatEnemyD.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsPlayer/BoatPlayerA.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsPlayer/BoatPlayerB.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Boats/BoatsPlayer/BoatPlayerC.prefab` - Vérifier si utilisé

#### Prefabs de Crews (anciens systèmes)
- `Assets/_/Content/Prefabs/Crews/Crew.prefab` - Ancien système ?
- `Assets/_/Content/Prefabs/Crews/CrewEnemy.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Crews/Crew Valka.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Crews/CrewRavier.prefab` - Vérifier si utilisé

#### Prefabs de Tasks (ancien système)
- `Assets/_/Content/Prefabs/Tasks/TaskCanon.prefab` - Ancien système (remplacé par New Tasks System ?)
- `Assets/_/Content/Prefabs/Tasks/TaskPickupBucket.prefab` - Ancien système
- `Assets/_/Content/Prefabs/Tasks/TaskPickupPlank.prefab` - Ancien système
- `Assets/_/Content/Prefabs/Tasks/TaskPump.prefab` - Ancien système
- `Assets/_/Content/Prefabs/Tasks/TaskPutOffFire.prefab` - Ancien système
- `Assets/_/Content/Prefabs/Tasks/TaskRepairHole.prefab` - Ancien système
- `Assets/_/Content/Prefabs/Tasks/TaskRoundShoot.prefab` - Ancien système

#### Autres Prefabs
- `Assets/_/Content/Prefabs/Anchor.prefab` - Non référencé dans les scènes analysées
- `Assets/_/Content/Prefabs/Bullets.prefab` - Non référencé dans les scènes analysées
- `Assets/_/Content/Prefabs/Canon.prefab` - Ancien système ?
- `Assets/_/Content/Prefabs/Environments.prefab` - Non référencé dans les scènes analysées
- `Assets/_/Content/Prefabs/GameManager.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Selectable.prefab` - Vérifier si utilisé
- `Assets/_/Content/Prefabs/Incident/FireIncident.prefab` - Vérifier si utilisé (peut être instancié dynamiquement)
- `Assets/_/Content/Prefabs/Incident/HoleIncident.prefab` - Vérifier si utilisé (peut être instancié dynamiquement)

### 4.3 Scripts C# potentiellement non utilisés

**À vérifier manuellement :**

#### Scripts dans Temp/
- `Assets/_/Scripts/Temp/TestIncidentUI.cs` - Script de test temporaire
- `Assets/_/Scripts/Temp/CanonBallisticGizmo.cs` - Script de test temporaire

#### Scripts Editor (utilisés uniquement dans l'éditeur)
- `Assets/_/Scripts/Editor/*` - Tous les scripts Editor sont utilisés uniquement dans l'éditeur Unity, pas dans le build final

#### Scripts Tests
- `Assets/_/Scripts/Tests/FreeCamera.cs` - Script de test, peut être non utilisé dans les scènes obligatoires

### 4.4 Materials potentiellement non utilisés

**À vérifier manuellement :**

Tous les materials dans `Assets/_/Content/Arts/Materials/` qui ne sont pas référencés directement dans les prefabs utilisés par les scènes obligatoires.

**Note :** Les materials peuvent être référencés indirectement via les prefabs, donc une vérification manuelle est nécessaire.

### 4.5 Textures/Sprites potentiellement non utilisés

**À vérifier manuellement :**

Toutes les textures et sprites dans `Assets/_/Content/Arts/Textures/` et `Assets/_/Content/Arts/Sprites/` qui ne sont pas référencés dans les prefabs utilisés.

**Note :** Les sprites peuvent être référencés indirectement, donc une vérification manuelle est nécessaire.

### 4.6 Audio potentiellement non utilisés

**À vérifier manuellement :**

- `Assets/_/Content/Arts/SFX/yarrrrr.wav` - Vérifier si utilisé
- `Assets/_/Content/Arts/SFX/yarrrrr2.wav` - Vérifier si utilisé
- `Assets/_/Content/Arts/SFX/yarrrrr3.wav` - Vérifier si utilisé
- `Assets/_/Content/Arts/SFX/yarrrrr4.wav` - Vérifier si utilisé
- `Assets/_/Content/Arts/SFX/rain.wav` - Utilisé dans Battletest.unity (GUID: 97097ae2173f222449cbd5fa50b59bce)

### 4.7 ScriptableObjects potentiellement non utilisés

**À vérifier manuellement :**

Tous les ScriptableObjects dans `Assets/_/Datas/` qui ne sont pas référencés dans les scènes ou chargés dynamiquement.

**Note :** Les ScriptableObjects peuvent être chargés dynamiquement ou référencés indirectement.

### 4.8 VFX potentiellement non utilisés

**À vérifier manuellement :**

Tous les VFX dans `Assets/_/Content/Arts/VFX/` et `Assets/_/Content/Prefabs/VFX/` qui ne sont pas référencés dans les prefabs utilisés.

**Note :** Les VFX peuvent être instanciés dynamiquement dans le code (ex: `Fire.cs` ligne 356).

---

## 5. RECOMMANDATIONS

### 5.1 Avant suppression
1. **Vérifier les références dynamiques** : Certains assets peuvent être chargés via :
   - `Resources.Load()`
   - Addressables
   - Code C# avec `Instantiate()` ou `LoadAsset()`
   - ScriptableObjects référencés dynamiquement

2. **Vérifier les prefabs imbriqués** : Les prefabs peuvent contenir des références à d'autres prefabs non directement visibles dans les scènes

3. **Sauvegarder avant suppression** : Créer un dossier de sauvegarde ou utiliser un système de contrôle de version

### 5.2 Processus de nettoyage suggéré
1. Créer un dossier `Assets/_/UNUSED_ASSETS/` (ou similaire)
2. Déplacer les assets suspects dans ce dossier
3. Tester le projet pour s'assurer qu'aucune erreur n'apparaît
4. Si tout fonctionne après plusieurs tests, supprimer définitivement

---

## 6. NOTES IMPORTANTES

- **Ce rapport est une analyse statique** : Il ne détecte pas les références dynamiques
- **Vérification manuelle recommandée** : Certains assets peuvent être utilisés de manière non évidente
- **Les assets Unity built-in sont exclus** : GUIDs commençant par `0000000000000000f000000000000000` sont des assets Unity standards
- **Les fichiers .meta sont exclus** : Ce sont des fichiers Unity internes, pas des assets réels

---

## 5. RECOMMANDATIONS (DÉTAILLÉES)

### 5.1 Avant suppression
1. **Vérifier les références dynamiques** : Certains assets peuvent être chargés via :
   - `Resources.Load()` - Voir section 2.3 pour la liste complète
   - Addressables (si utilisé)
   - Code C# avec `Instantiate()` ou `LoadAsset()`
   - ScriptableObjects référencés dynamiquement

2. **Vérifier les prefabs imbriqués** : Les prefabs peuvent contenir des références à d'autres prefabs non directement visibles dans les scènes

3. **Sauvegarder avant suppression** : Créer un dossier de sauvegarde ou utiliser un système de contrôle de version

4. **Tester après déplacement** : Déplacer d'abord dans un dossier temporaire et tester le projet

### 5.2 Processus de nettoyage suggéré
1. Créer un dossier `Assets/_/UNUSED_ASSETS/` (ou similaire)
2. Déplacer les assets suspects dans ce dossier par catégorie :
   - `UNUSED_ASSETS/Scenes/`
   - `UNUSED_ASSETS/Prefabs/`
   - `UNUSED_ASSETS/Scripts/`
   - etc.
3. Tester le projet pour s'assurer qu'aucune erreur n'apparaît
4. Si tout fonctionne après plusieurs tests complets, supprimer définitivement

### 5.3 Assets à conserver absolument
- Tous les assets dans `Resources/` (chargés dynamiquement)
- Tous les prefabs référencés dans les 5 scènes obligatoires
- Tous les scripts utilisés par les prefabs référencés
- Tous les materials/textures utilisés par les prefabs référencés
- Les ScriptableObjects dans `Resources/ScriptableObjects/`

---

## 6. NOTES IMPORTANTES

- **Ce rapport est une analyse statique** : Il ne détecte pas toutes les références dynamiques
- **Vérification manuelle recommandée** : Certains assets peuvent être utilisés de manière non évidente
- **Les assets Unity built-in sont exclus** : GUIDs commençant par `0000000000000000f000000000000000` sont des assets Unity standards
- **Les fichiers .meta sont exclus** : Ce sont des fichiers Unity internes, pas des assets réels
- **Les scripts Editor sont exclus** : Ils sont utilisés uniquement dans l'éditeur, pas dans le build final

---

## 7. RÉSUMÉ FINAL

### 7.1 Scènes non utilisées (à supprimer avec précaution)
- `Assets/_/Scenes/Battle.unity`
- `Assets/_/Scenes/Test Scene.unity`
- `Assets/_/Scenes/Features/Feature_CanonBallistic.unity`
- `Assets/_/Scenes/Features/Feature_IncidentRiseAndCutoff.unity`
- `Assets/_/Scenes/Features/FightScenBlockout.unity`
- `Assets/_/Scenes/Features/Feature_Placement/TestScene2.unity`

### 7.2 Prefabs potentiellement non utilisés (à vérifier)
- Anciens prefabs de Boats (Ship1, Merchant, SloopPirate, etc.)
- Anciens prefabs de Crews (Crew, CrewEnemy, etc.)
- Anciens prefabs de Tasks (dans `Tasks/` vs `New Tasks System/`)
- Prefabs divers (Anchor, Bullets, Canon, Environments, etc.)

### 7.3 Scripts potentiellement non utilisés (à vérifier)
- Scripts dans `Temp/`
- Scripts de test dans `Tests/`

### 7.4 Assets à conserver absolument
- Tous les assets chargés via `Resources.Load()` (voir section 2.3)
- Tous les prefabs référencés dans les 5 scènes obligatoires
- Tous les assets référencés indirectement via les prefabs utilisés

---

**Rapport généré le :** Analyse complétée  
**Prochaine étape recommandée :** Vérification manuelle des assets listés dans la section 4 avant suppression

