using System.Collections.Generic;
using UnityEngine;

public class EnemyRegistry : MonoBehaviour
{
    public static readonly List<EnemyRegistry> All = new List<EnemyRegistry>();

    public bool isBat;
    public Health Health { get; private set; }

    private void Awake()
    {
        Health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        All.Add(this);
    }
    private void OnDisable()
    {
        All.Remove(this);
    }
}
