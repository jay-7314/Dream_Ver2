using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class StartFacing : MonoBehaviour
{
   [SerializeField] float Direction = -1f;

    private void Start()
    {
        PlayerController p = FindFirstObjectByType<PlayerController>();
        if(p !=null) p.SetFacing(Direction);
    }
}
