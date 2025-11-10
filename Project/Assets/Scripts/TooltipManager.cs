using UnityEngine;
using TMPro;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager _instance;
    public TextMeshProUGUI textComponent;
    public RectTransform backgroundRect;
    public Vector2 offset = new Vector2(0, 20); // khoảng cách từ đỉnh button đến tooltip

    private void Awake()
    {
        gameObject.SetActive(true);

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Hiển thị tooltip ở vị trí trên của Button
    /// </summary>
    public void ShowTooltip(string message, RectTransform targetButton)
    {
        gameObject.SetActive(true);
        textComponent.text = message;

        // Lấy vị trí trên đỉnh của button
        Vector3[] corners = new Vector3[4];
        targetButton.GetWorldCorners(corners);
        Vector3 topCenter = (corners[1] + corners[2]) / 2f; // giữa cạnh trên

        // Chuyển từ tọa độ thế giới về màn hình
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, topCenter);

        // Gán vị trí cho tooltip
        RectTransform tooltipRect = GetComponent<RectTransform>();
        tooltipRect.position = screenPos + offset;
    }

    public void HideToolTip()
    {
        gameObject.SetActive(false);
        textComponent.text = string.Empty;
    }
}
