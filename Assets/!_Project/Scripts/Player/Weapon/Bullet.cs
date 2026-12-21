using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
    float damage;
    float speed;
    float lifeLeft;
    string weaponName;
    Transform owner;

    public void Init(float dmg, float spd, float range, string fromWeapon, Transform shotBy)
    {
        damage = dmg;
        speed = spd;
        lifeLeft = range / spd;   // живём ровно до конца дальности
        weaponName = fromWeapon;
        owner = shotBy;
    }

    void Update()
    {
        Vector3 from = transform.position;
        float stepLen = speed * Time.deltaTime;
        Vector3 step = transform.forward * stepLen;

        // отладка: жёлтый луч по пути пули, виден в Scene-вью
        Debug.DrawRay(from, step, Color.yellow, 0.5f);

        if (Physics.Raycast(from, transform.forward, out var hit, stepLen))
        {
            // не стреляем в себя
            if (owner != null && hit.collider.transform.root == owner.root)
            {
                transform.position = from + step; // просто летим дальше
            }
            else
            {
                hit.collider.SendMessageUpwards("TakeDamage", damage,
                    SendMessageOptions.DontRequireReceiver);
                Debug.Log($"{weaponName}: попал в {hit.collider.name}, урон {damage}");
                BulletPool.Return(gameObject);
                return;
            }
        }
        else
        {
            transform.position = from + step;
        }

        lifeLeft -= Time.deltaTime;
        if (lifeLeft <= 0f) BulletPool.Return(gameObject);
    }
}

public class BulletPool
{
    static readonly Stack<GameObject> pool = new();

    public static Bullet Get(Vector3 pos, Quaternion rot)
    {
        GameObject go = pool.Count > 0 ? pool.Pop() : CreateBullet();
        go.transform.position = pos;
        go.transform.rotation = rot;
        go.SetActive(true);
        return go.GetComponent<Bullet>();
    }

    public static void Return(GameObject go)
    {
        go.SetActive(false);
        pool.Push(go);
    }

    static GameObject CreateBullet()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bullet";

        // маленький шар
        go.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);

        var col = go.GetComponent<Collider>();
        if (col != null) Object.Destroy(col); // попадание ловит рейкаст, коллайдер не нужен

        var rend = go.GetComponent<Renderer>();
        rend.material = new Material(Shader.Find("Standard"));
        rend.material.color = Color.yellow;
        rend.material.EnableKeyword("_EMISSION");
        rend.material.SetColor("_EmissionColor", Color.yellow * 2f); // светится в тёмной арене

        go.AddComponent<Bullet>();
        Object.DontDestroyOnLoad(go);
        return go;
    }
}
