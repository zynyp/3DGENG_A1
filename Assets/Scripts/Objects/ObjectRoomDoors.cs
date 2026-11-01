using UnityEngine;

public class ObjectGateDoors : MonoBehaviour
{
    [SerializeField] private float      amtOpen;
    [SerializeField] private float durationOpen;

    [SerializeField] private Transform tDoorL;
    [SerializeField] private Transform tDoorR;

    private  bool       canOpen;
    private float timeStartOpen;

    private Vector3 posStartDoorL;
    private Vector3 posStartDoorR;

    private void Start()
    {
              canOpen = false;
        timeStartOpen = 0.0f;

        posStartDoorL = tDoorL.position;
        posStartDoorR = tDoorR.position;
    }

    private void Update()
    {
        if (canOpen && Time.time - timeStartOpen < durationOpen)
        {
            tDoorL.position = tDoorL.position.WithX(posStartDoorL.x + amtOpen * (Time.time - timeStartOpen) / durationOpen);
            tDoorR.position = tDoorR.position.WithX(posStartDoorR.x - amtOpen * (Time.time - timeStartOpen) / durationOpen);
        }
    }

    public void Open()
    {
              canOpen = true;
        timeStartOpen = Time.time;
    }
}
