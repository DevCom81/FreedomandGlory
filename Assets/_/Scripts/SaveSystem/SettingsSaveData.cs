using System;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Contient toutes les données des paramètres utilisateur à sauvegarder.
    /// Aucune logique métier, uniquement des données.
    /// </summary>
    [Serializable]
    public class SettingsSaveData
    {
        [Header("Audio")]
        [Tooltip("Volume master (0.0 à 1.0)")]
        public float masterVolume = 1.0f;

        [Tooltip("Volume de la musique (0.0 à 1.0)")]
        public float musicVolume = 1.0f;

        [Tooltip("Volume des effets sonores (0.0 à 1.0)")]
        public float sfxVolume = 1.0f;

        [Header("Graphics")]
        [Tooltip("Qualité graphique (index dans QualitySettings.names)")]
        public int graphicsQuality = 2;
        
        [Tooltip("Résolution (largeur)")]
        public int resolutionWidth = 1920;
        
        [Tooltip("Résolution (hauteur)")]
        public int resolutionHeight = 1080;
        
        [Tooltip("Mode plein écran")]
        public bool fullscreen = true;

        [Header("Language")]
        [Tooltip("Code de langue (ex: 'fr', 'en')")]
        public string languageCode = "fr";

        /// <summary>
        /// Constructeur par défaut avec valeurs par défaut.
        /// </summary>
        public SettingsSaveData()
        {
            // Valeurs par défaut si aucune sauvegarde n'existe
            masterVolume = 1.0f;
            musicVolume = 1.0f;
            sfxVolume = 1.0f;
            graphicsQuality = 2;
            resolutionWidth = 1920;
            resolutionHeight = 1080;
            fullscreen = true;
            languageCode = "fr";
        }

        /// <summary>
        /// Crée une copie des données de paramètres.
        /// </summary>
        public SettingsSaveData Clone()
        {
            return new SettingsSaveData
            {
                masterVolume = this.masterVolume,
                musicVolume = this.musicVolume,
                sfxVolume = this.sfxVolume,
                graphicsQuality = this.graphicsQuality,
                resolutionWidth = this.resolutionWidth,
                resolutionHeight = this.resolutionHeight,
                fullscreen = this.fullscreen,
                languageCode = this.languageCode
            };
        }
    }
}

