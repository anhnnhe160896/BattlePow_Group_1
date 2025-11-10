using UnityEngine;
using UnityEngine.EventSystems;

public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea]
    public string message;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (TooltipManager._instance != null)
            TooltipManager._instance.ShowTooltip(message, rectTransform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipManager._instance != null)
            TooltipManager._instance.HideToolTip();
    }
}
