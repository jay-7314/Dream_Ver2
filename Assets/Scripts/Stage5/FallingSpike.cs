using System.Collections;
using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    [SerializeField] float fallSpeed = 8f;
    [SerializeField] float lifeTime = 6f;
    [SerializeField] float stayTime = 0.5f;
    [SerializeField] float fadeTime = 0.5f;

    int groundLayer;
    bool landed;
    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (landed) return;
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (landed) return;
        if (other.gameObject.layer == groundLayer)
        {
            landed = true;
            StartCoroutine(FadeOut());
        }
    }

    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(stayTime);

        if (col != null) col.enabled = false;

        if (sr != null)
        {
            Color c = sr.color;
            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                c.a = 1f - t / fadeTime;
                sr.color = c;
                yield return null;
            }
        }

        Destroy(gameObject);
    }
}