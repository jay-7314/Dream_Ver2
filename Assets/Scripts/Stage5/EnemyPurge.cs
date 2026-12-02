using System.Collections.Generic;
using UnityEngine;

public class EnemyPurge : MonoBehaviour
{
    [SerializeField] GameObject[] keep;

    public void PurgeAll()
    {
        List<EnemyRegistry> list = new List<EnemyRegistry>(EnemyRegistry.All);
        foreach (EnemyRegistry e in list)
        {
            if (e == null) continue;
            if (IsKept(e.gameObject)) continue;
            Destroy(e.gameObject);
        }
    }

    bool IsKept(GameObject g)
    {
        foreach(GameObject k in keep)
        {
            if (k == g) return true;
        }
        return false;
    }
}
