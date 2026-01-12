using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Version UI du LootableBarrel pour fonctionner dans un Canvas.
/// Utilise un composant Image (transparent) au lieu d'un Collider2D.
/// </summary>
[RequireComponent(typeof(Image))]
public class LootableBarrelUI : MonoBehaviour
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
    private Image barrelImage;
    
    private void Awake()
    {
        barrelImage = GetComponent<Image>();
        if (barrelImage == null)
        {
            Debug.LogError($"[LootableBarrelUI] {gameObject.name} doit avoir un composant Image!");
            return;
        }
        
        // Rendre l'image transparente mais cliquable
        // L'image doit être présente pour que le GraphicRaycaster la détecte
        if (barrelImage.color.a > 0.01f)
        {
            // Si l'image n'est pas déjà transparente, la rendre transparente
            Color c = barrelImage.color;
            c.a = 0f; // Complètement transparent
            barrelImage.color = c;
        }
        
        // S'assurer que l'image est cliquable
        barrelImage.raycastTarget = true;
        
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
    }
    
    /// <summary>
    /// Appelé quand la zone est survolée (peut être appelé par LootableBarrelManager)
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
        if (!CanLoot())
        {
            // Afficher un message si le tonneau est déjà looté
            if (hasBeenLooted && !canLootMultipleTimes)
            {
                // Afficher le popup avec le message d'erreur
                if (lootPopup != null)
                {
                    lootPopup.ShowMessage("Vous avez déjà fouillé cet endroit");
                }
                
                // Jouer un son si disponible
                PlaySFX(emptySFX);
            }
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
            Debug.LogWarning($"[LootableBarrelUI] {gameObject.name}: Treasure Database non assignée!");
            return false;
        }
        
        // Vérifier l'InventoryManager
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning($"[LootableBarrelUI] {gameObject.name}: InventoryManager introuvable!");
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
            if (treasure == null) continue;
            
            // Utilise le même système d'inventaire que les récompenses de bataille
            InventoryManager.Instance.AddItem(treasure.id);
            itemsLooted++;
            lastLootedTreasure = treasure; // Garder le dernier trésor pour l'affichage
            
            Debug.Log($"[LootableBarrelUI] {gameObject.name}: Looté {treasure.displayName} (ID: {treasure.id})");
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
            
            // Optionnel: Désactiver l'image si on ne peut plus loot
            if (!canLootMultipleTimes)
            {
                if (barrelImage != null)
                    barrelImage.raycastTarget = false; // Ne plus être cliquable
                
                // Mettre à jour le label
                if (hoverLabel != null)
                    hoverLabel.text = lootedText;
            }
            
            // Feedback visuel
            OnLooted(itemsLooted);
        }
        else
        {
            Debug.LogWarning($"[LootableBarrelUI] {gameObject.name}: Aucun trésor trouvé dans la base de données!");
        }
    }
    
    private void OnLooted(int itemsCount)
    {
        // Ici vous pouvez ajouter:
        // - Animation de particules
        // - Message UI temporaire
        // - Effet visuel sur le tonneau
        // etc.
        
        Debug.Log($"[LootableBarrelUI] {gameObject.name}: {itemsCount} objet(s) looté(s)!");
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
}
