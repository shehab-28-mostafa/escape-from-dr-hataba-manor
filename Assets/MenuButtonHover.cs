using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Used by HorrorMainMenu. Added to every menu button by code; you never add it by hand.
// On hover: the label turns blood red, grows slightly, and "> <" markers appear.
public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text label;
    public GameObject arrows;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.red;
    public Action onHover;

    void OnEnable() { SetHover(false); }
    void OnDisable() { SetHover(false); }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHover(true);
        if (onHover != null) onHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHover(false);
    }

    void SetHover(bool on)
    {
        if (label != null)
        {
            label.color = on ? hoverColor : normalColor;
            label.transform.localScale = on ? Vector3.one * 1.08f : Vector3.one;
        }
        if (arrows != null) arrows.SetActive(on);
    }
}
