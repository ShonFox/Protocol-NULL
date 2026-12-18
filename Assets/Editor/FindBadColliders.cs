#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class FindBadColliders
{
    [MenuItem("Tools/Найти объекты с минус-скейлом")]
    static void Find()
    {
        foreach (Transform t in Object.FindObjectsOfType<Transform>())
        {
            if (t.localScale.x < 0 || t.localScale.y < 0 || t.localScale.z < 0)
                Debug.LogWarning($"Минус в Scale: {t.name}", t.gameObject);
        }
        Debug.Log("Проверка закончена");
    }
}
#endif
