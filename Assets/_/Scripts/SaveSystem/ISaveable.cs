namespace SaveSystem
{
    /// <summary>
    /// Interface que doivent implémenter tous les objets qui veulent être sauvegardés.
    /// Permet au SaveManager d'appeler automatiquement SaveData() et LoadData().
    /// </summary>
    public interface ISaveable
    {
        /// <summary>
        /// Sauvegarde les données de cet objet dans la structure SaveData.
        /// </summary>
        /// <param name="data">Structure de données de sauvegarde à remplir</param>
        void SaveData(SaveData data);

        /// <summary>
        /// Charge les données depuis la structure SaveData et les applique à cet objet.
        /// </summary>
        /// <param name="data">Structure de données de sauvegarde à lire</param>
        void LoadData(SaveData data);
    }
}

