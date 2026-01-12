using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Script pour créer des zones cliquables 2D qui donnent des trésors aléatoires.
/// Utilise le même système que les récompenses de bataille (InventoryManager).
/// Supporte à la fois les Collider2D (monde 2D) et les Image (Canvas UI).
/// </summary>
public class LootableBarrel : MonoBehaviour
{
    [Header("Loot Settings")]
    [SerializeField] private SO_TreasureDatabase treasureDatabase;
    [SerializeField] private int minLootCount = 1;
    [SerializeField] private int maxLootCount = 3;
    [SerializeField] private ItemType lootType = ItemType.Treasure;
    
    [Header("Loot Behavior")]
    [Tooltip("Si vrai, le tonneau peut être looté plusieurs fois")]
    [SerializeField] private bool canLootMultipleTimes = false;
    
    [Header("Visual Feedback")]
    [Tooltip("Label optionnel qui s'affiche au survol")]
    [SerializeField] private TMP_Text hoverLabel;
    [Tooltip("Texte à afficher au survol (ex: 'Tonneau', 'Coffre', etc.)")]
    [SerializeField] private string displayName = "Tonneau";
    [Tooltip("Texte affiché quand le tonneau est déjà looté")]
    [SerializeField] private string lootedText = "Vide";
    
    [Header("Audio Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lootSFX;
    [SerializeField] private AudioClip emptySFX;
    
    [Header("Loot Popup")]
    [Tooltip("Popup UI qui s'affiche quand un trésor est looté (optionnel)")]
    [SerializeField] private LootPopupUI lootPopup;
    
    private bool hasBeenLooted = false;
    private Collider2D barrelCollider;
    private Image barrelImage;
    private bool isInCanvas = false;
    
    private void Awake()
    {
        // Vérifier si on est dans un Canvas
        Canvas canvas = GetComponentInParent<Canvas>();
        isInCanvas = canvas != null;
        
        if (isInCanvas)
        {
            // Si dans un Canvas, utiliser Image
            barrelImage = GetComponent<Image>();
            if (barrelImage == null)
            {
                Debug.Log($"[LootableBarrel] {gameObject.name}: Ajout du composant Image pour Canvas...");
                barrelImage = gameObject.AddComponent<Image>();
                // Rendre transparent mais cliquable
                Color c = Color.white;
                c.a = 0f;
                barrelImage.color = c;
                barrelImage.raycastTarget = true;
                Debug.Log($"[LootableBarrel] {gameObject.name}: ✓ Composant Image ajouté automatiquement pour Canvas (RaycastTarget: {barrelImage.raycastTarget})");
            }
            else
            {
                // S'assurer que l'image est cliquable
                barrelImage.raycastTarget = true;
                // Rendre transparent si nécessaire
                if (barrelImage.color.a > 0.01f)
                {
                    Color c = barrelImage.color;
                    c.a = 0f;
                    barrelImage.color = c;
                }
                // Image existante trouvée
            }
        }
        else
        {
            // Si dans le monde 2D, utiliser Collider2D
            barrelCollider = GetComponent<Collider2D>();
            if (barrelCollider == null)
            {
                barrelCollider = gameObject.AddComponent<BoxCollider2D>();
                Debug.LogWarning($"[LootableBarrel] {gameObject.name}: Collider2D ajouté automatiquement");
            }
        }
        
        // Trouver le label si non assigné
        if (hoverLabel == null)
            hoverLabel = GetComponentInChildren<TMP_Text>(true);
        
        if (hoverLabel != null)
        {
            hoverLabel.text = displayName;
            hoverLabel.gameObject.SetActive(false);
        }
        
        // Trouver l'AudioSource si non assigné
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        // Initialisation terminée
    }
    
    /// <summary>
    /// Appelé quand la zone est survolée (peut être appelé par PortMapManager ou un système similaire)
    /// </summary>
    public void SetHovered(bool hovered)
    {
        if (hoverLabel == null)
            return;
        
        if (!hovered)
        {
            hoverLabel.gameObject.SetActive(false);
            return;
        }
        
        // Afficher le texte approprié selon l'état
        if (hasBeenLooted && !canLootMultipleTimes)
            hoverLabel.text = lootedText;
        else
            hoverLabel.text = displayName;
        
        hoverLabel.gameObject.SetActive(true);
    }
    
    /// <summary>
    /// Méthode principale pour looter le tonneau. Peut être appelée depuis un système de gestion de clics.
    /// </summary>
    public void OnLoot()
    {
        // Vérifier d'abord si déjà looté (AVANT CanLoot qui vérifie aussi la DB)
        if (hasBeenLooted && !canLootMultipleTimes)
        {
            // Afficher le popup avec le message d'erreur
            if (lootPopup != null)
            {
                lootPopup.ShowMessage("Vous avez déjà fouillé cet endroit");
            }
            
            // Jouer un son si disponible
            PlaySFX(emptySFX);
            return;
        }
        
        // Vérifier les autres conditions (DB, InventoryManager)
        if (!CanLoot())
        {
            return;
        }
        
        LootBarrel();
    }
    
    private bool CanLoot()
    {
        // Vérifier si déjà looté
        if (!canLootMultipleTimes && hasBeenLooted)
            return false;
        
        // Vérifier la base de données
        if (treasureDatabase == null)
        {
            Debug.LogWarning($"[LootableBarrel] {gameObject.name}: Treasure Database non assignée!");
            return false;
        }
        
        // Vérifier l'InventoryManager
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning($"[LootableBarrel] {gameObject.name}: InventoryManager introuvable!");
            return false;
        }
        
        return true;
    }
    
    private void LootBarrel()
    {
        // Même logique que GenerateVictoryTreasures() dans EndGameUI.cs
        int lootCount = Random.Range(minLootCount, maxLootCount + 1);
        int itemsLooted = 0;
        
        SO_Treasure lastLootedTreasure = null;
        
        for (int i = 0; i < lootCount; i++)
        {
            // Utilise la même méthode que les récompenses de bataille
            SO_Treasure treasure = treasureDatabase.GetRandomTreasure(lootType);
            if (treasure == null)
            {
                Debug.LogWarning($"[LootableBarrel] {gameObject.name}: Aucun trésor trouvé pour le type {lootType}");
                continue;
            }
            
            // Utilise le même système d'inventaire que les récompenses de bataille
            InventoryManager.Instance.AddItem(treasure.id);
            itemsLooted++;
            lastLootedTreasure = treasure; // Garder le dernier trésor pour l'affichage
            
            // Trésor ajouté à l'inventaire
        }
        
        if (itemsLooted > 0)
        {
            hasBeenLooted = true;
            PlaySFX(lootSFX);
            
            // Afficher le popup si disponible
            if (lootPopup != null && lastLootedTreasure != null)
            {
                lootPopup.ShowLoot(lastLootedTreasure);
            }
            
            // Optionnel: Désactiver le collider/image si on ne peut plus loot
            // MAIS on garde le raycastTarget actif pour pouvoir afficher le message d'erreur
            if (!canLootMultipleTimes)
            {
                // NE PAS désactiver le raycastTarget/collider pour permettre de cliquer et voir le message d'erreur
                // On garde juste le flag hasBeenLooted pour empêcher le loot
                
                // Mettre à jour le label
                if (hoverLabel != null)
                    hoverLabel.text = lootedText;
            }
            
            // Feedback visuel
            OnLooted(itemsLooted);
        }
        else
        {
            Debug.LogWarning($"[LootableBarrel] {gameObject.name}: Aucun trésor trouvé dans la base de données!");
        }
    }
    
    private void OnLooted(int itemsCount)
    {
        // Ici vous pouvez ajouter:
        // - Animation de particules
        // - Message UI temporaire ("+1 Trésor trouvé!")
        // - Effet visuel sur le tonneau
        // - Notification dans l'UI d'inventaire
        // etc.
    }
    
    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySFX(clip);
        }
    }
    
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Afficher la zone de clic dans l'éditeur
        Gizmos.color = hasBeenLooted && !canLootMultipleTimes ? Color.red : Color.yellow;
        var col = GetComponent<Collider2D>();
        if (col is BoxCollider2D box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.offset, box.size);
        }
        else if (col is CircleCollider2D circle)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireSphere(circle.offset, circle.radius);
        }
    }
#endif
}
