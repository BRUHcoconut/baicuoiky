using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image bgImage;
    private TextMeshProUGUI[] texts;

    private readonly Color normalBg = new Color32(13, 22, 34, 240);
    private readonly Color hoverBg = new Color32(112, 248, 222, 255);
    private readonly Color normalText = new Color32(229, 238, 243, 255);
    private readonly Color hoverText = new Color32(7, 12, 19, 255);

    private void Awake()
    {
        bgImage = GetComponent<Image>();
        texts = GetComponentsInChildren<TextMeshProUGUI>();
    }

    private void OnEnable() => SetHighlight(false);

    public void OnPointerEnter(PointerEventData eventData) => SetHighlight(true);

    public void OnPointerExit(PointerEventData eventData) => SetHighlight(false);

    private void SetHighlight(bool isHovered)
    {
        if (bgImage != null) bgImage.color = isHovered ? hoverBg : normalBg;
        foreach (var t in texts)
        {
            if (t != null) t.color = isHovered ? hoverText : normalText;
        }
    }
}