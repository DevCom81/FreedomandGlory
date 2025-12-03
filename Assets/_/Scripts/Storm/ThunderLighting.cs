using UnityEngine;
using System.Collections;

public class LightningController : MonoBehaviour
{
    public Light lightning;
    public AudioSource thunder;

    private void OnEnable()
    {
        StartCoroutine(LightningRoutine());
    }

    IEnumerator LightningRoutine()
    {
        while (true)
        {
            if (lightning == null || thunder == null)
            {
                Debug.LogError("LightningController : Référence manquante !");
                yield break;
            }

            yield return new WaitForSeconds(Random.Range(4f, 12f));

            // Flash
            lightning.intensity = Random.Range(6f, 14f);
            yield return new WaitForSeconds(0.1f);
            lightning.intensity = 0f;

            // Delay avant tonnerre
            yield return new WaitForSeconds(Random.Range(0.5f, 2f));

            // Jouer tonnerre
            thunder.Play();

            Debug.Log("⚡ Éclair + Tonnerre joué.");
        }
    }
}
