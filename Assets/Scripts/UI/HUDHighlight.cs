using UnityEngine;
using TMPro;

public class HUDHighlight : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void SetTextPickup(GameObject obj)
    {
        this.text.text = $"Pickup {obj.name}";
    }

    public void SetTextPickup(string name)
    {
        this.text.text = $"Pickup {name}";
    }

    public void SetTextRaw(string text)
    {
        this.text.text = text;
    }
}
