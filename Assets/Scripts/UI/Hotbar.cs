using UnityEngine;
using UnityEngine.UI;

public class Hotbar : MonoBehaviour
{
    [SerializeField] private Transform[] tSlots;
    [SerializeField] private Transform tSelection;

    private Image[] icons;

    private void Start()
    {
        icons = new Image[tSlots.Length];
        for (int i = 0; i < icons.Length; i++)
        {
            Image icon = tSlots[i].GetChild(0).GetComponent<Image>();
            icon.enabled = false;

            icons[i] = icon;
        }

        bool hasSlots = tSlots.Length > 0;
        if (hasSlots) SetSelection(0);

        tSelection.gameObject.SetActive(hasSlots);
    }

    public void SetSelection(int i)
    {
        if (i < 0 || i >= tSlots.Length) return;
        tSelection.position = tSlots[i].position.WithZ(tSelection.position.z);
    }

    public void SetIcon(int i, Sprite sprite)
    {
        if (i < 0 || i >= tSlots.Length) return;

        icons[i].sprite = sprite;
        icons[i].enabled = sprite != null;
    }
}
