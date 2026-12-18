using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public int weaponIndex = 1;
    public float pickupRadius = 1.5f;

    [Header("Вращение и парение")]
    public float spinSpeed = 90f;     // градусов в секунду
    public float bobHeight = 0.3f;    // высота покачивания
    public float bobSpeed = 2f;       // скорость покачивания

    Transform player;
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        var pm = FindObjectOfType<WeaponManager>();
        if (pm != null) player = pm.transform;
    }

    void Update()
    {
        // крутим и покачиваем
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        // подбор по близости
        if (player == null) return;
        if (Vector3.Distance(transform.position, player.position) <= pickupRadius)
        {
            player.GetComponentInParent<WeaponManager>().Pickup(weaponIndex);
            Destroy(gameObject);
        }
    }
}
