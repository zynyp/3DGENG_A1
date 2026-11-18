using UnityEngine;

public class HurtTarget : MonoBehaviour
{
    [SerializeField] private GameObject pfHurt;

    public void Hurt()
    {
        GameObject hurt = Instantiate(pfHurt, transform);
        hurt.SetActive(true);
    }
}
