using UnityEngine;
using UnityEngine.UI;

public class HintMessage : MonoBehaviour
{
    [Header("Текст подсказки")]
    public string message = "Зажмите Tab — откроется инвентарь";

    [Header("Настройки показа")]
    public float showDuration = 5f;   // сколько секунд висит
    public float fadeDuration = 1.5f; // сколько секунд тает

    Text label;
    float timer;

    void Start()
    {
        // канвас с текстом
        var go = new GameObject("HintCanvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90; // чуть ниже колеса оружия

        var textGo = new GameObject("HintText");
        textGo.transform.SetParent(go.transform, false);
        label = textGo.AddComponent<Text>();
        label.text = message;
        label.alignment = TextAnchor.UpperCenter;
        label.fontSize = 26;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.color = new Color(1f, 1f, 1f, 0.9f);

        var rt = label.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 1f);   // верх экрана
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(800, 60);
        rt.anchoredPosition = new Vector2(0, -40); // отступ 40px сверху

        timer = showDuration + fadeDuration;
    }

    void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.deltaTime;

        // сначала висит, потом тает
        if (timer < fadeDuration)
        {
            float a = Mathf.Clamp01(timer / fadeDuration);
            var c = label.color;
            c.a = a * 0.9f;
            label.color = c;
        }

        if (timer <= 0f)
            Destroy(label.transform.parent.gameObject); // убираем за собой
    }
}
