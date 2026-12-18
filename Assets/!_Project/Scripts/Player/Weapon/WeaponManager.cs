using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Оружие: перетащите все, порядок = порядок переключения")]
    public GameObject[] weapons;

    [Header("Стартовое оружие (индекс в списке)")]
    public int startIndex = 0;

    int current;
    bool[] owned;               // что уже подобрано

    void Start()
    {
        owned = new bool[weapons.Length];

        // всё спрятано, не подобрано
        for (int i = 0; i < weapons.Length; i++)
            weapons[i].SetActive(false);

        // стартовое — в руки и в «инвентарь»
        current = startIndex;
        weapons[current].SetActive(true);
        owned[current] = true;
    }

    void Update()
    {
        // переключение колесом мыши или клавишей Q — только между подобранным
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) Next();
        if (scroll < 0f) Prev();
        if (Input.GetKeyDown(KeyCode.Q)) Next();
    }

    void Next() => Switch((current + 1) % weapons.Length);
    void Prev() => Switch((current - 1 + weapons.Length) % weapons.Length);

    public void Switch(int index)
    {
        if (!owned[index] || index == current) return;

        weapons[current].SetActive(false);
        weapons[index].SetActive(true);
        current = index;
        Debug.Log($"Оружие: {weapons[current].name}");
    }

    // подбор оружия: вызывается из WeaponPickup
    public void Pickup(int index)
    {
        if (owned[index])
        {
            // уже есть — просто переключаемся на него
            Switch(index);
            return;
        }

        owned[index] = true;
        Switch(index);
    }

    // --- методы для колеса оружия (WeaponWheel) ---

    public bool IsOwned(int index) => owned[index];
    public string GetWeaponName(int index) => weapons[index].name;
    public int CurrentIndex => current;

    public System.Collections.Generic.List<int> GetOwned()
    {
        var list = new System.Collections.Generic.List<int>();
        for (int i = 0; i < owned.Length; i++)
            if (owned[i]) list.Add(i);
        return list;
    }
}
