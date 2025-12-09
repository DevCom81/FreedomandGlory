using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollspeed = 20f;

    [SerializeField] private GameObject creditsCanvas;

    private RectTransform _rect;
    private Vector2 _initialAnchoredPosition;
    private bool _wasActive;

    // Start is called before the first frame update
    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        if (_rect != null)
        {
            _initialAnchoredPosition = _rect.anchoredPosition;
        }

        _wasActive = creditsCanvas != null && creditsCanvas.activeInHierarchy;
    }

    void Update()
    {
        HandleCreditsScroll();
    }


    // Handle the scrolling of the credits
    private void HandleCreditsScroll()
    {
        bool isActive = creditsCanvas == null ? true : creditsCanvas.activeInHierarchy;

        if (creditsCanvas != null && isActive && !_wasActive)
        {
            if (_rect != null)
            {
                _rect.anchoredPosition = _initialAnchoredPosition;
            }
            else
            {
                transform.position = Vector3.zero;
            }
        }

        _wasActive = isActive;

        if (isActive)
        {
            transform.Translate(Vector3.up * scrollspeed * Time.deltaTime);
        }
    }
}