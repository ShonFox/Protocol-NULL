using UnityEngine;
using System.Collections.Generic;

public class PlayerShooting : MonoBehaviour
{
    public WeaponManager manager;

    Camera cam;
    float nextShotTime;

    // патроны: у каждого оружия свой счётчик
    Dictionary<WeaponStats, int> ammo = new Dictionary<WeaponStats, int>();

    // перезарядка
    bool reloading;
    float reloadLeft;
    WeaponStats reloadingWeapon;

    void Start()
    {
        if (manager == null) manager = GetComponent<WeaponManager>();
        cam = Camera.main;
    }

    void Update()
    {
        // не стреляем, когда открыто колесо
        if (WeaponWheel.IsOpen) return;

        // идёт перезарядка? тикаем таймер
        if (reloading)
        {
            reloadLeft -= Time.deltaTime;
            if (reloadLeft <= 0f)
            {
                ammo[reloadingWeapon] = reloadingWeapon.magazineSize;
                reloading = false;
                Debug.Log($"{reloadingWeapon.displayName}: перезаряжен");
            }
            return; // во время перезарядки не стреляем
        }

        var stats = GetActiveStats();
        if (stats == null) return;

        // ПКМ — перезарядка
        if (Input.GetMouseButtonDown(1)) TryReload(stats);

        // автоогонь на ЛКМ
        if (Input.GetMouseButton(0))
        {
            if (GetAmmo(stats) <= 0)
            {
                Debug.Log($"{stats.displayName}: пусто, перезарядка (ПКМ)");
                return;
            }

            if (Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + 1f / (stats.fireRate * PlayerBuffs.Instance.FireMult);
                ammo[stats]--;
                Shoot(stats);
            }
        }
    }

    int GetAmmo(WeaponStats w)
    {
        if (!ammo.ContainsKey(w)) ammo[w] = w.magazineSize;
        return ammo[w];
    }

    void TryReload(WeaponStats w)
    {
        if (GetAmmo(w) == w.magazineSize)
        {
            Debug.Log($"{w.displayName}: магазин полный");
            return;
        }

        reloading = true;
        reloadLeft = w.reloadTime * PlayerBuffs.Instance.RelMult;
        reloadingWeapon = w;
        Debug.Log($"{w.displayName}: перезарядка ({w.reloadTime} c)...");
    }

    WeaponStats GetActiveStats()
    {
        var go = manager.weapons[manager.CurrentIndex];
        return go != null ? go.GetComponent<WeaponStats>() : null;
    }

    void Shoot(WeaponStats w)
    {
        // прицельная точка: луч мыши до плоскости на высоте дула
        var muzzle = w.muzzle;
        var plane = new Plane(Vector3.up, muzzle.position);

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!plane.Raycast(ray, out float dist)) return;

        Vector3 aim = ray.GetPoint(dist);
        Vector3 dir = aim - muzzle.position;
        dir.y = 0f;
        dir.Normalize();

        float half = w.spreadAngle * 0.5f;
        for (int i = 0; i < w.pellets; i++)
        {
            float a = (w.pellets > 1) ? Random.Range(-half, half) : 0f;
            Vector3 d = Quaternion.Euler(0, a, 0) * dir;

            var bullet = BulletPool.Get(w.muzzle.position, Quaternion.LookRotation(d));
            bullet.Init(w.damage * PlayerBuffs.Instance.DmgMult, w.bulletSpeed, w.range, w.displayName, transform.root);


        }
    }
}
