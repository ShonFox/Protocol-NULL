using UnityEngine;
using UnityEngine.UI;

public class BuffUI : MonoBehaviour
{
    Text label;

    void Start()
    {
        var go = new GameObject("BuffCanvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 80;

        var textGo = new GameObject("BuffText");
        textGo.transform.SetParent(go.transform, false);
        label = textGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 20;
        label.alignment = TextAnchor.UpperLeft;
        label.color = Color.white;

        var rt = label.rectTransform;
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(400, 160);
        rt.anchoredPosition = new Vector2(20, -20);
    }

    void Update()
    {
        var buffs = PlayerBuffs.Instance;
        if (buffs == null || label == null) return;

        string s = $"Здоровье: {Mathf.RoundToInt(buffs.health)}/{Mathf.RoundToInt(buffs.maxHealth)}";

        foreach (var t in buffs.ActiveTypes)
            s += $"\n{Pickup.NameOf(t)} — {buffs.TimeLeft(t):0.0} с";

        label.text = s;
    }
}
