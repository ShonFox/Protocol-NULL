using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    public GameObject crosshairPrefab;   // сплющенный цилиндр или спрайт-маркер
    public float aimHeight = 1f;         // высота плоскости прицеливания (пояс персонажа)
    public float turnSpeed = 15f;        // скорость поворота корпуса

    Plane aimPlane;
    Transform crosshair;
    Vector3 aimPoint;

    void Start()
    {
        // горизонтальная плоскость на высоте пояса — стреляем "в одной плоскости"
        aimPlane = new Plane(Vector3.up, new Vector3(0, aimHeight, 0));
        crosshair = Instantiate(crosshairPrefab).transform;
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (aimPlane.Raycast(ray, out float dist))
        {
            aimPoint = ray.GetPoint(dist);
            crosshair.position = aimPoint;

            Vector3 dir = aimPoint - transform.position;
            dir.y = 0;

            // мертвая зона: прицел близко — держим последнее направление
            if (dir.magnitude > 1.5f)
            {
                Quaternion look = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, look, turnSpeed * Time.deltaTime);
            }
        }
    }


    public Vector3 GetAimDirection()
    {
        return (aimPoint - transform.position).normalized;
    }
}
