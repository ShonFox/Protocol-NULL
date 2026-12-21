using UnityEngine;
using System.Collections.Generic;

public enum BuffType { Health, Defense, Speed, Damage, Weapon }

public class PlayerBuffs : MonoBehaviour
{
    public static PlayerBuffs Instance { get; private set; }

    [Header("Здоровье")]
    public float maxHealth = 100f;
    public float health;

    [Header("Сила бонусов")]
    public float buffDuration = 10f;      // секунд действия временных бонусов
    public float healthBonus = 30f;       // сколько лечит бонус здоровья

    public float defenseMult = 0.5f;      // получаемый урон x0.5
    public float speedMult = 1.5f;        // скорость x1.5
    public float damageMult = 2f;         // урон x2
    public float fireRateMult = 2f;       // скорострельность x2
    public float reloadMult = 0.5f;       // перезарядка в 2 раза быстрее

    // активные бонусы: тип -> время окончания (по Time.time)
    readonly Dictionary<BuffType, float> active = new Dictionary<BuffType, float>();

    public float DefMult => Get(BuffType.Defense) ? defenseMult : 1f;
    public float SpdMult => Get(BuffType.Speed) ? speedMult : 1f;
    public float DmgMult => Get(BuffType.Damage) ? damageMult : 1f;
    public float FireMult => Get(BuffType.Weapon) ? fireRateMult : 1f;
    public float RelMult => Get(BuffType.Weapon) ? reloadMult : 1f;

    bool Get(BuffType t) => active.ContainsKey(t) && active[t] > Time.time;

    // сколько осталось у бонуса (для интерфейса)
    public float TimeLeft(BuffType t)
    {
        return Get(t) ? active[t] - Time.time : 0f;
    }

    // какие бонусы сейчас активны (для интерфейса)
    public IEnumerable<BuffType> ActiveTypes
    {
        get
        {
            foreach (var pair in active)
                if (pair.Value > Time.time) yield return pair.Key;
        }
    }

    void Awake()
    {
        Instance = this;
        health = maxHealth;
    }

    public void Apply(BuffType type)
    {
        if (type == BuffType.Health)
        {
            health = Mathf.Min(maxHealth, health + healthBonus);
            Debug.Log($"Здоровье восстановлено: {health}/{maxHealth}");
            return;
        }

        if (Get(type))
            Debug.Log($"Бонус «{Pickup.NameOf(type)}» перезапущен на {buffDuration} с");
        else
            Debug.Log($"Бонус «{Pickup.NameOf(type)}» активен {buffDuration} с");

        active[type] = Time.time + buffDuration; // тот же тип — просто обновит время
    }

    public void TakeDamage(float dmg)
    {
        float taken = dmg * DefMult;
        health -= taken;
        Debug.Log($"Игрок получил {taken:0.0}, осталось {health:0}");
        if (health <= 0f) Debug.Log("Игрок погиб"); // сюда потом смерть/рестарт
    }
}
