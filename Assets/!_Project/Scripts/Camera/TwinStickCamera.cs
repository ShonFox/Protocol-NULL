using UnityEngine;

public class TwinStickCamera : MonoBehaviour
{
    public Transform target;
    public float height = 14f;
    public float sideOffset = 6f;
    public float followSpeed = 4f;
    public float deadZone = 2f;      // радиус мертвой зоны (в метрах): дальше — камера едет

    Vector3 anchor;                  // точка, к которой привязана камера

    void Start()
    {
        anchor = target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // игрок убежал из мертвой зоны — точка привязки догоняет его
        Vector3 offset = target.position - anchor;
        offset.y = 0;

        if (offset.magnitude > deadZone)
        {
            Vector3 excess = offset - offset.normalized * deadZone;
            anchor += excess * Mathf.Clamp01(followSpeed * Time.deltaTime);
        }

        transform.position = anchor + new Vector3(sideOffset, height, -sideOffset);
        transform.LookAt(anchor + Vector3.up * 1f);
    }
}
