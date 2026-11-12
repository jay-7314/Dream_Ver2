using System.Collections;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] float disappearDelay = 1.5f;

    public void OnDied()
    {
        GetComponent<EnemyChase>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponentInChildren<Animator>().SetTrigger("die");
        StartCoroutine(DisappearRoutine());
    }
    IEnumerator DisappearRoutine()
    {
        yield return CoroutineData.GetWaitForSeconds(disappearDelay);
        gameObject.SetActive(false);
    }
}
