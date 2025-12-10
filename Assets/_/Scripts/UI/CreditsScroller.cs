using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollspeed = 20f;

    [SerializeField] private GameObject creditsCanvas;

    private RectTransform _rect;
    private Vector2 _initialAnchoredPosition;
    private Vector3 _initialLocalPosition;
    private bool _wasActive;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        if (_rect != null)
        {
            _initialAnchoredPosition = _rect.anchoredPosition;
        }
        else
        {
            _initialLocalPosition = transform.localPosition;
        }

        _wasActive = creditsCanvas != null && creditsCanvas.activeInHierarchy;
    }

    private void OnEnable()
    {
        if (_rect != null)
        {
            _rect.anchoredPosition = _initialAnchoredPosition;
        }
        else
        {
            transform.localPosition = _initialLocalPosition;
        }

        _wasActive = creditsCanvas == null ? true : creditsCanvas.activeInHierarchy;
    }

    private void Update()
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
                transform.localPosition = _initialLocalPosition;
            }
        }

        _wasActive = isActive;

        if (isActive)
        {
            if (_rect != null)
            {
                _rect.anchoredPosition += Vector2.up * (scrollspeed * Time.deltaTime);
            }
            else
            {
                transform.localPosition += Vector3.up * (scrollspeed * Time.deltaTime);
            }
        }
    }
}