using UnityEngine;

public static class LootDropper
{
    static readonly BuffType[] types =
    {
        BuffType.Health, BuffType.Defense, BuffType.Speed, BuffType.Damage, BuffType.Weapon
    };

    public static void TryDrop(Vector3 pos)
    {
        float roll = Random.Range(0f, 100f);
        if (roll >= 75f) return; // 25% — ничего не выпало

        BuffType type = types[Mathf.FloorToInt(roll / 15f)]; // каждый тип — свои 15%

        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Pickup_" + Pickup.NameOf(type);
        go.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        go.transform.position = pos + Vector3.up * 0.5f;

        var col = go.GetComponent<Collider>();
        if (col != null) Object.Destroy(col);  // подбор по дистанции, коллайдер не нужен

        go.AddComponent<Pickup>().Init(type);
    }
}

public class Pickup : MonoBehaviour
{
    BuffType type;
    float lifeLeft = 20f;   // сколько лежит на земле
    float spin;
    Vector3 basePos;

    public void Init(BuffType t)
    {
        type = t;
        basePos = transform.position;

        var rend = GetComponent<Renderer>();
        var m = new Material(Shader.Find("Standard"));
        Color c = ColorOf(t);
        m.color = c;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * 2.5f); // светится, видно в тёмной арене
        rend.material = m;
    }

    public static Color ColorOf(BuffType t)
    {
        switch (t)
        {
            case BuffType.Health: return Color.green;
            case BuffType.Defense: return Color.blue;
            case BuffType.Speed: return Color.cyan;
            case BuffType.Damage: return Color.red;
            default: return Color.yellow; // оружие
        }
    }

    public static string NameOf(BuffType t)
    {
        switch (t)
        {
            case BuffType.Health: return "Здоровье";
            case BuffType.Defense: return "Защита";
            case BuffType.Speed: return "Скорость";
            case BuffType.Damage: return "Урон";
            default: return "Оружие";
        }
    }

    void Update()
    {
        // вращается и покачивается — сразу читается как «подбираемое»
        spin += Time.deltaTime * 120f;
        transform.rotation = Quaternion.Euler(0, spin, 0);
        transform.position = basePos + Vector3.up * Mathf.Sin(spin * Mathf.Deg2Rad) * 0.12f;

        lifeLeft -= Time.deltaTime;
        if (lifeLeft <= 0f) { Destroy(gameObject); return; }

        var p = PlayerBuffs.Instance;
        if (p != null && Vector3.Distance(transform.position, p.transform.position) < 1.5f)
        {
            p.Apply(type);
            Debug.Log($"Подобран бонус: {NameOf(type)}");
            Destroy(gameObject);
        }
    }
}
