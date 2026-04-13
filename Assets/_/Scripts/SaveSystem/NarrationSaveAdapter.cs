using Narration;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Gère la sauvegarde et le chargement de l'état narratif :
    /// position (scène/passage), choix effectués, résultat de bataille.
    /// Écrit directement sur les ScriptableObjects qui persistent entre les scènes,
    /// ce qui garantit que NarrationManager.Initialize() lit les bonnes valeurs.
    /// </summary>
    public class NarrationSaveAdapter : MonoBehaviour, ISaveable
    {
        [SerializeField] private SO_NarrationData narrationData;
        [SerializeField] private SO_BattleResult battleResult;

        private string _lastKnownChapterID = "";
        private bool _loaded = false;

        public void SaveData(SaveData data)
        {
            _loaded = false;

            if (data?.narrative == null) return;
            if (narrationData == null)
            {
                Debug.LogWarning("[NarrationSaveAdapter] Aucune référence à SO_NarrationData");
                return;
            }

            // Position narrative
            data.narrative.currentSceneID = narrationData.CurrentSceneID ?? "";
            data.narrative.currentPassageID = narrationData.CurrentPassageID ?? "";

            // Chapter ID : lu depuis NarrationManager si disponible, sinon dernière valeur connue
            var nm = Object.FindObjectOfType<NarrationManager>();
            if (nm != null)
                _lastKnownChapterID = nm.CurrentChapter?.name ?? "";
            data.narrative.currentChapterID = _lastKnownChapterID;

            // Choix narratifs
            if (narrationData.Choices != null)
            {
                data.narrative.narrativeChoices = new SerializableDictionary<string, string>();
                foreach (var kvp in narrationData.Choices)
                    data.narrative.narrativeChoices[kvp.Key] = kvp.Value;
            }

            // Résultat de bataille
            if (battleResult != null)
            {
                data.narrative.lastBattleResult = (int)battleResult.Result;
                data.narrative.victoryPassageID = battleResult.VictoryPassageID ?? "";
                data.narrative.defeatPassageID = battleResult.DefeatPassageID ?? "";
            }

            // Tutoriel
            data.narrative.tutorialDone = Narration.PassageReader.TutorialDone;

            Debug.Log($"[NarrationSaveAdapter] Sauvegarde : Chapitre={data.narrative.currentChapterID} Scène={data.narrative.currentSceneID} Passage={data.narrative.currentPassageID} Choix={data.narrative.narrativeChoices?.Count ?? 0} Bataille={(EBattleResult)data.narrative.lastBattleResult}");
        }

        public void LoadData(SaveData data)
        {
            if (_loaded) return;
            _loaded = true;

            if (data?.narrative == null) return;

            if (narrationData != null)
            {
                narrationData.CurrentSceneID = data.narrative.currentSceneID;
                narrationData.CurrentPassageID = data.narrative.currentPassageID;

                if (narrationData.Choices != null)
                    narrationData.Choices.Clear();

                if (data.narrative.narrativeChoices != null && narrationData.Choices != null)
                    foreach (var kvp in data.narrative.narrativeChoices)
                        narrationData.Choices[kvp.Key] = kvp.Value;
            }

            if (battleResult != null)
            {
                battleResult.Result = (EBattleResult)data.narrative.lastBattleResult;
                battleResult.VictoryPassageID = data.narrative.victoryPassageID;
                battleResult.DefeatPassageID = data.narrative.defeatPassageID;
            }

            _lastKnownChapterID = data.narrative.currentChapterID;

            // Tutoriel
            Narration.PassageReader.TutorialDone = data.narrative.tutorialDone;

            Debug.Log($"[NarrationSaveAdapter] Chargement : Scène={data.narrative.currentSceneID} Passage={data.narrative.currentPassageID} Choix={data.narrative.narrativeChoices?.Count ?? 0} Bataille={(EBattleResult)data.narrative.lastBattleResult}");
        }
    }
}
