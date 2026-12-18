using UnityEngine;
using UnityEngine.UI;

public class WeaponWheel : MonoBehaviour
{
    public WeaponManager manager;

    [Header("Настройки колеса")]
    public float radius = 170f;      // радиус колеса — теперь больше
    public float deadZone = 25f;     // мёртвая зона в центре
    public bool slowMotion = true;   // замедление времени, как в GTA

    public static bool IsOpen { get; private set; }

    Canvas canvas;
    GameObject slotsRoot;
    Image[] slotImages;
    Text[] slotLabels;
    int[] slotOwner;
    Text centerText;

    int highlighted = -1;
    Color normalColor = new Color(1f, 1f, 1f, 0.35f);   // спокойное — прозрачнее
    Color highlightColor = new Color(1f, 0.9f, 0.3f, 0.55f); // жёлтое — прозрачнее

    void Start()
    {
        if (manager == null) manager = FindObjectOfType<WeaponManager>();
        BuildCanvas();
        canvas.enabled = false;
    }

    void BuildCanvas()
    {
        var go = new GameObject("WeaponWheelCanvas");
        canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        go.AddComponent<GraphicRaycaster>();

        // круглый полупрозрачный фон
        var bg = new GameObject("BG");
        bg.transform.SetParent(canvas.transform, false);
        var bgImg = bg.AddComponent<Image>();
        bgImg.sprite = MakeCircleSprite(new Color(0f, 0f, 0f, 0.45f));
        var bgRect = bgImg.rectTransform;
        bgRect.anchorMin = bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.sizeDelta = new Vector2(radius * 2 + 60, radius * 2 + 60);
        bgRect.anchoredPosition = Vector2.zero;

        // текст в центре
        var centerGo = new GameObject("CenterLabel");
        centerGo.transform.SetParent(bg.transform, false);
        centerText = centerGo.AddComponent<Text>();
        centerText.alignment = TextAnchor.MiddleCenter;
        centerText.fontSize = 24;
        centerText.font = GetFont();
        centerText.color = Color.white;
        var crt = centerText.rectTransform;
        crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0.5f);
        crt.sizeDelta = new Vector2(220, 60);
        crt.anchoredPosition = Vector2.zero;
    }

    Font GetFont()
    {
        // в Unity 2021 встроенный шрифт — Arial; LegacyRuntime появится только в 2022
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    // --- генерация спрайтов кодом ---

    Sprite MakeCircleSprite(Color color)
    {
        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - c) / c;
                float dy = (y - c) / c;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, r <= 1f ? color : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    Sprite MakeSectorSprite(int count, int index)
    {
        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size / 2f;
        float step = 360f / count;
        float sweep = step - 4f;              // зазор между дольками
        float innerFrac = 0.42f;              // дырка в центре (кольцо)

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - c) / c;
                float dy = (y - c) / c;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;

                // сектор №0 — строго вверх, дальше ПО ЧАСОВОЙ (как подписи)
                float rel = Mathf.DeltaAngle(ang, 90f - index * step);
                bool inSector = Mathf.Abs(rel) <= sweep / 2f;
                bool inRing = r >= innerFrac && r <= 1f;

                tex.SetPixel(x, y, (inSector && inRing) ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    // строим слоты из ПОДОБРАННОГО оружия
    void RebuildSlots()
    {
        if (slotsRoot != null) Destroy(slotsRoot);
        slotsRoot = new GameObject("Slots");
        slotsRoot.transform.SetParent(canvas.transform, false);

        var owned = manager.GetOwned();
        int n = owned.Count;
        slotImages = new Image[n];
        slotLabels = new Text[n];
        slotOwner = new int[n];

        float wheelSize = radius * 2 + 40;

        for (int k = 0; k < n; k++)
        {
            int weaponIndex = owned[k];
            slotOwner[k] = weaponIndex;

            float step = 360f / n;
            float ang = 90f - k * step;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad),
                                      Mathf.Sin(ang * Mathf.Deg2Rad));

            // сектор-долька: спрайт уже нарисован на своём месте — не крутим
            var slot = new GameObject("Sector_" + manager.GetWeaponName(weaponIndex));
            slot.transform.SetParent(slotsRoot.transform, false);
            var img = slot.AddComponent<Image>();
            img.sprite = MakeSectorSprite(n, k);
            img.color = normalColor;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(wheelSize, wheelSize);
            rt.anchoredPosition = Vector2.zero;

            // подпись НА дольке
            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(slotsRoot.transform, false);
            var txt = labelGo.AddComponent<Text>();
            txt.text = manager.GetWeaponName(weaponIndex);
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = 18;
            txt.color = Color.white;
            txt.font = GetFont();
            var trt = txt.rectTransform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.sizeDelta = new Vector2(140, 40);
            trt.anchoredPosition = dir * radius * 0.7f;

            slotImages[k] = img;
            slotLabels[k] = txt;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) Open();

        if (IsOpen)
        {
            HighlightUnderMouse();
            if (Input.GetKeyUp(KeyCode.Tab)) Close();
        }
    }

    void Open()
    {
        RebuildSlots();
        IsOpen = true;
        canvas.enabled = true;
        if (slowMotion) Time.timeScale = 0.2f;
    }

    void Close()
    {
        IsOpen = false;
        canvas.enabled = false;
        Time.timeScale = 1f;

        if (highlighted >= 0 && slotOwner[highlighted] != manager.CurrentIndex)
            manager.Switch(slotOwner[highlighted]);
        highlighted = -1;
    }

    void HighlightUnderMouse()
    {
        if (slotImages == null || slotImages.Length == 0) return;

        Vector2 m = (Vector2)Input.mousePosition
                  - new Vector2(Screen.width / 2f, Screen.height / 2f);

        if (m.magnitude < deadZone) { SetHighlight(-1); return; }

        int n = slotImages.Length;
        float step = 360f / n;
        float ang = Mathf.Atan2(m.y, m.x) * Mathf.Rad2Deg;
        float rel = Mathf.Repeat(90f - ang, 360f);
        int k = Mathf.RoundToInt(rel / step) % n;

        float diff = Mathf.Abs(Mathf.DeltaAngle(rel, k * step));
        SetHighlight(diff <= step / 2f + 1f ? k : -1);
    }

    void SetHighlight(int k)
    {
        if (k == highlighted) return;
        highlighted = k;
        for (int i = 0; i < slotImages.Length; i++)
        {
            bool on = (i == k);
            slotImages[i].color = on ? highlightColor : normalColor;
            slotLabels[i].color = on ? Color.black : Color.white;
        }
        centerText.text = (k >= 0) ? manager.GetWeaponName(slotOwner[k])
                                   : manager.GetWeaponName(manager.CurrentIndex);
    }
}
