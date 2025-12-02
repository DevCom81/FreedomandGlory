using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SocialLinks : MonoBehaviour
{
    [SerializeField] private string DiscordLink;
    [SerializeField] private string TikTokLink;
    [SerializeField] private Button DiscordButton;
    [SerializeField] private Button TikTokButton;

    void Start()
    {
        TikTokButton.onClick.AddListener(() => {Application.OpenURL(TikTokLink);});
        DiscordButton.onClick.AddListener(() => {Application.OpenURL(DiscordLink);});
    }
}
