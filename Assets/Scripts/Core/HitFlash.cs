using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] SpriteRenderer sr;
    [SerializeField] Color flashColor = Color.red;
    [SerializeField] float flashTime = 0.1f;

    Color original;
    Coroutine running;

    private void Awake()
    {
        original = sr.color;
    }

    public void Flash()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        sr.color = flashColor;
        yield return CoroutineData.GetWaitForSeconds(flashTime);
        sr.color = original;
        running = null;
    }
}
