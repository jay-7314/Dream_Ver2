using System.Collections;
using UnityEngine;

public class FloorSpike : MonoBehaviour
{
    [SerializeField] float riseHeight = 1f;
    [SerializeField] float riseTime = 0.15f;
    [SerializeField] float stayTime = 1f;
    [SerializeField] float sinkTime = 0.4f;

    Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    IEnumerator Start()
    {
        Vector3 shownPos = transform.position;
        Vector3 hiddenPos = shownPos + Vector3.down * riseHeight;

        transform.position = hiddenPos;
        if(col != null) col.enabled = false;

        yield return Move(hiddenPos, shownPos, riseTime);

        if(col!= null) col.enabled = true;
        yield return CoroutineData.GetWaitForSeconds(stayTime);

        if(col != null) col.enabled=false;
        yield return Move(shownPos, hiddenPos, sinkTime);

        Destroy(gameObject);
    }

    IEnumerator Move(Vector3 from, Vector3 to, float time)
    {
        float t = 0f;
        while(t < time)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(from, to, t / time);
            yield return null;
        }
        transform.position = to;
    }
}
