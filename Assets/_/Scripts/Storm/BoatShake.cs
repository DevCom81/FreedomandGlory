using UnityEngine;

/// <summary>
/// Script pour simuler le tangage et le roulis d'un bateau pendant une tempête.
/// Peut être attaché directement au bateau ou à un GameObject séparé qui référence le bateau.
/// </summary>
public class BoatShake : MonoBehaviour
{
    [Header("Référence du Bateau")]
    [Tooltip("Transform du bateau à faire tanguer. Si null, utilise le transform de ce GameObject.")]
    public Transform boatTransform;

    [Header("Paramètres de Tangage (Pitch - Rotation X)")]
    [Tooltip("Amplitude du tangage (avant/arrière) en degrés")]
    [Range(0f, 30f)]
    public float pitchAmplitude = 5f;
    
    [Tooltip("Fréquence du tangage (vitesse de balancement)")]
    [Range(0.1f, 5f)]
    public float pitchFrequency = 1.2f;
    
    [Tooltip("Offset de phase pour le tangage (pour varier le mouvement)")]
    [Range(0f, 360f)]
    public float pitchPhase = 0f;

    [Header("Paramètres de Roulis (Roll - Rotation Z)")]
    [Tooltip("Amplitude du roulis (gauche/droite) en degrés")]
    [Range(0f, 30f)]
    public float rollAmplitude = 3f;
    
    [Tooltip("Fréquence du roulis (vitesse de balancement)")]
    [Range(0.1f, 5f)]
    public float rollFrequency = 0.8f;
    
    [Tooltip("Offset de phase pour le roulis")]
    [Range(0f, 360f)]
    public float rollPhase = 90f;

    [Header("Paramètres de Lacet (Yaw - Rotation Y)")]
    [Tooltip("Amplitude du lacet (rotation horizontale) en degrés")]
    [Range(0f, 10f)]
    public float yawAmplitude = 1f;
    
    [Tooltip("Fréquence du lacet")]
    [Range(0.1f, 3f)]
    public float yawFrequency = 0.5f;
    
    [Tooltip("Offset de phase pour le lacet")]
    [Range(0f, 360f)]
    public float yawPhase = 45f;

    [Header("Contrôle")]
    [Tooltip("Active ou désactive le tangage")]
    public bool isShaking = true;
    
    [Tooltip("Intensité globale du tangage (multiplie toutes les amplitudes)")]
    [Range(0f, 2f)]
    public float intensityMultiplier = 1f;

    [Header("Smoothness")]
    [Tooltip("Vitesse de transition vers la rotation cible (0 = instantané, 1 = très lent)")]
    [Range(0f, 1f)]
    public float smoothness = 0.1f;

    // Rotation initiale sauvegardée
    private Vector3 initialRotation;
    private Vector3 targetRotation;
    private Vector3 currentRotation;

    private void Awake()
    {
        // Si boatTransform n'est pas assigné, utiliser le transform de ce GameObject
        if (boatTransform == null)
        {
            boatTransform = transform;
        }
    }

    private void Start()
    {
        // Sauvegarder la rotation initiale
        if (boatTransform != null)
        {
            initialRotation = boatTransform.localEulerAngles;
            currentRotation = initialRotation;
            targetRotation = initialRotation;
        }
        else
        {
            Debug.LogError("[BoatShake] Aucun transform de bateau assigné !");
            enabled = false;
        }
    }

    private void Update()
    {
        if (boatTransform == null || !isShaking)
        {
            // Si désactivé, retourner progressivement à la rotation initiale
            if (boatTransform != null && smoothness > 0)
            {
                targetRotation = initialRotation;
                currentRotation = Vector3.Lerp(currentRotation, targetRotation, Time.deltaTime / smoothness);
                boatTransform.localEulerAngles = currentRotation;
            }
            return;
        }

        // Calculer les rotations avec des phases différentes pour un mouvement plus naturel
        float time = Time.time;
        
        // Tangage (Pitch - X) : mouvement avant/arrière
        float pitch = Mathf.Sin(time * pitchFrequency + pitchPhase * Mathf.Deg2Rad) * pitchAmplitude * intensityMultiplier;
        
        // Roulis (Roll - Z) : mouvement gauche/droite
        float roll = Mathf.Sin(time * rollFrequency + rollPhase * Mathf.Deg2Rad) * rollAmplitude * intensityMultiplier;
        
        // Lacet (Yaw - Y) : légère rotation horizontale
        float yaw = Mathf.Sin(time * yawFrequency + yawPhase * Mathf.Deg2Rad) * yawAmplitude * intensityMultiplier;

        // Calculer la rotation cible
        targetRotation = initialRotation + new Vector3(pitch, yaw, roll);

        // Appliquer avec smoothness si nécessaire
        if (smoothness > 0)
        {
            currentRotation = Vector3.Lerp(currentRotation, targetRotation, Time.deltaTime / smoothness);
            boatTransform.localEulerAngles = currentRotation;
        }
        else
        {
            boatTransform.localEulerAngles = targetRotation;
        }
    }

    /// <summary>
    /// Active ou désactive le tangage du bateau.
    /// </summary>
    public void SetShaking(bool shaking)
    {
        isShaking = shaking;
    }

    /// <summary>
    /// Définit l'intensité du tangage (0 = aucun mouvement, 1 = normal, 2 = double).
    /// </summary>
    public void SetIntensity(float intensity)
    {
        intensityMultiplier = Mathf.Clamp(intensity, 0f, 2f);
    }

    /// <summary>
    /// Réinitialise la rotation du bateau à sa position initiale.
    /// </summary>
    public void ResetRotation()
    {
        if (boatTransform != null)
        {
            boatTransform.localEulerAngles = initialRotation;
            currentRotation = initialRotation;
            targetRotation = initialRotation;
        }
    }

    private void OnDisable()
    {
        // Réinitialiser la rotation quand le script est désactivé
        ResetRotation();
    }
}
