using Fight;
using TMPro;
using UnityEngine;

public class ResourceMissingUI : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI MissingResourceText { get; private set; }
    [field: SerializeField] public float DurationVisible { get; set; } = 3f;
    public float CurrentTime { get; set; } = 0f;

    private void Start()
    {
        if (MissingResourceText != null)
            MissingResourceText.gameObject.SetActive(false);

        CurrentTime = DurationVisible;
    }

    private void Update()
    {
        if (!MissingResourceText.gameObject.activeSelf)
            return;

        CurrentTime += Time.deltaTime;

        if (CurrentTime >= DurationVisible)
        {
            MissingResourceText.gameObject.SetActive(false);
        }
    }

    public void OnTaskStartFailed(TaskClickableObject clickable)
    {
        if (clickable == null)
        {
            MissingResourceText.gameObject.SetActive(false);
            return;
        }

        if (clickable.resourceNeeded != ResourceType.None)
        {
            MissingResourceText.text =
                $"Besoin de <u>{clickable.resourceNeeded}</u> pour la tache <u>{clickable.action}</u>";
            MissingResourceText.gameObject.SetActive(true);
        }
        else
        {
            MissingResourceText.gameObject.SetActive(false);
        }

        CurrentTime = 0f;
    }
}