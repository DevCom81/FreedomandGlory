using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager Instance { get; private set; }

    [System.Serializable]
    public class LocationBackground
    {
        public string locationID;
        public Sprite backgroundSprite;
    }

    [Header("Background")]
    [SerializeField] private Image backgroundImage;

    [Header("Locations")]
    [SerializeField] private List<LocationBackground> locations;

    private Dictionary<string, Sprite> locationMap;
    private Sprite defaultBackgroundSprite;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Sauvegarder le sprite initial du background
        if (backgroundImage != null)
        {
            defaultBackgroundSprite = backgroundImage.sprite;
        }

        locationMap = new Dictionary<string, Sprite>();

        foreach (var loc in locations)
        {
            if (!string.IsNullOrEmpty(loc.locationID) && loc.backgroundSprite != null)
            {
                if (!locationMap.ContainsKey(loc.locationID))
                    locationMap.Add(loc.locationID, loc.backgroundSprite);
            }
        }
    }

    public void OpenLocation(string locationID)
    {
        if (string.IsNullOrEmpty(locationID))
        {
            Debug.LogWarning("Location ID is null or empty");
            return;
        }

        if (backgroundImage == null)
        {
            Debug.LogError("Background Image is not assigned!");
            return;
        }

        if (locationMap.TryGetValue(locationID, out var sprite))
        {
            backgroundImage.sprite = sprite;
            Debug.Log($"Background changed to location: {locationID}");
        }
        else
        {
            Debug.LogWarning($"Location '{locationID}' not found in locationMap. Available locations: {string.Join(", ", locationMap.Keys)}");
        }
    }

    /// <summary>
    /// Revient au background de départ (carte principale).
    /// </summary>
    public void ReturnToMainMap()
    {
        if (backgroundImage == null)
        {
            Debug.LogError("Background Image is not assigned!");
            return;
        }

        if (defaultBackgroundSprite == null)
        {
            Debug.LogWarning("Default background sprite is null. Cannot return to main map.");
            return;
        }

        backgroundImage.sprite = defaultBackgroundSprite;
        Debug.Log("Background returned to main map");
    }

    /// <summary>
    /// Vérifie si le background actuel est le background principal.
    /// </summary>
    public bool IsOnMainMap()
    {
        if (backgroundImage == null || defaultBackgroundSprite == null)
            return false;

        return backgroundImage.sprite == defaultBackgroundSprite;
    }
}
