using UnityEngine;

public class WeaponStats : MonoBehaviour
{
    [Header("Название (для колеса и логов)")]
    public string displayName = "Винтовка";

    [Header("Точка вылета пуль")]
    public Transform muzzle;      // пустой объект на конце ствола

    [Header("Характеристики")]
    public float damage = 10f;        // урон за пулю/дробину
    public float fireRate = 8f;       // выстрелов в секунду
    public float bulletSpeed = 40f;   // скорость пули, м/с
    public float range = 30f;         // дальность полёта, м

    [Header("Дробь (у винтовки всё по 1 и 0)")]
    public int pellets = 1;           // сколько пуль за выстрел
    public float spreadAngle = 0f;    // общий угол разброса, градусов

    [Header("Магазин и перезарядка")]
    public int magazineSize = 30;     // патронов в магазине
    public float reloadTime = 1.5f;   // секунд на перезарядку
}
