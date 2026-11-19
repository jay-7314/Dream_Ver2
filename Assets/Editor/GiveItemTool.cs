using UnityEditor;
using UnityEngine;

public static class GiveItemTool
{
    [MenuItem("Tools/Items/Give Selected Item (Play Mode)")]
    static void Give()
    {
        int given = 0;

        foreach (Object obj in Selection.objects)
        {
            ItemData item = obj as ItemData;
            if (item == null) continue;

            if (Inventory.Add(item, 1))
            {
                given++;
            }
            else
            {
                Debug.LogWarning(item.displayName + ": 가방이 가득 차서 넣지 못했습니다.");
            }
        }

        Debug.Log("아이템 " + given + "개를 가방에 넣었습니다.");
    }

    [MenuItem("Tools/Items/Give Selected Item (Play Mode)", true)]
    static bool GiveValidate()
    {
        return Application.isPlaying;
    }
}