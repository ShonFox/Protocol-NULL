using UnityEngine;

public class PoisonOrb : MonoBehaviour
{
    float damage;
    float speed;
    float lifeLeft;
    Transform owner;

    public void Init(float dmg, float spd, float range, Transform from)
    {
        damage = dmg;
        speed = spd;
        lifeLeft = range / spd;
        owner = from;

        var rend = GetComponent<Renderer>();
        var m = new Material(Shader.Find("Standard"));
        Color c = new Color(0.2f, 1f, 0.3f);
        m.color = c;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * 2.5f); // светится зелёным в тёмной арене
        rend.material = m;

        transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
    }

    void Update()
    {
        Vector3 from = transform.position;
        float stepLen = speed * Time.deltaTime;
        Vector3 step = transform.forward * stepLen;

        if (Physics.Raycast(from, transform.forward, out var hit, stepLen))
        {
            // не взрываемся о самого заклинателя
            if (owner != null && hit.collider.transform.root == owner.root)
            {
                transform.position = from + step;
            }
            else
            {
                var buffs = hit.collider.GetComponentInParent<PlayerBuffs>();
                if (buffs != null)
                {
                    buffs.TakeDamage(damage);
                    Debug.Log($"Яд попал в игрока: {damage}");
                }
                else
                {
                    Debug.Log($"Сгусток яда разбился о {hit.collider.name}");
                }
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            transform.position = from + step;
        }

        lifeLeft -= Time.deltaTime;
        if (lifeLeft <= 0f) Destroy(gameObject);
    }
}
