using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tooltip : MonoBehaviour
{
    private static Tooltip instance;

    [SerializeField]
    private new Camera camera;

    private Text tooltipText;
    private RectTransform backgroundRectTransform;

    private void Awake()
    {
        instance = this;
        backgroundRectTransform = transform.Find("Background").GetComponent<RectTransform>();
        tooltipText = transform.Find("Text").GetComponent<Text>();
        gameObject.SetActive(false);
    }
    private void ShowTooltip(string tooltipString, Vector3 position)
    {
        gameObject.SetActive(true);

        tooltipText.text = tooltipString;
        Vector2 textSize = new Vector2(tooltipText.preferredWidth, tooltipText.preferredHeight);
        backgroundRectTransform.sizeDelta = textSize;
        tooltipText.rectTransform.anchoredPosition = Vector2.zero;
        transform.position = position;
    }

    private void HideTooltip()
    {
        gameObject.SetActive(false);
    }

    public static void ShowTooltip_Static(string tooltipString, Vector3 position)
    {
        instance.ShowTooltip(tooltipString, position);
    }

    public static void HideTooltip_Static()
    {
        instance.HideTooltip();
    }

}
