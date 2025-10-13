using System.Collections;
using System.Collections.Generic;
using MainMenu;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    [SerializeField] private Image logoImage;
    [SerializeField] private float loadDuration;
    [SerializeField] private float logoFullyAppearsTime;

    public void Initialize()
    {
        StartCoroutine(SplashArtAnim());
    }

    void SetImageAlpha(Image _image, float _alpha)
    {
        Color color = _image.color;
        color.a = _alpha;
        _image.color = color;
    }
        
    IEnumerator SplashArtAnim()
    {
        float elapsedTime = 0f;
        SetImageAlpha(logoImage, 0);
        logoImage.gameObject.SetActive(true);

        // Waiting for scene to finish loading
        while (elapsedTime < loadDuration)
        {
            if (elapsedTime < logoFullyAppearsTime)
            {
                var alpha = Mathf.Lerp(0f, 1f, elapsedTime / logoFullyAppearsTime);
                SetImageAlpha(logoImage, alpha);
            }
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Loading is complete, you can perform additional actions here if necessary
        ProfileManager.Instance.QuickPlay(); // Temporary mesure to start the game without the menu scene
        SceneManager.LoadScene(1); //Loads Dialogue Scene
    }
}
