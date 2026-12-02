using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchFlicker : MonoBehaviour
{
    [SerializeField] Light2D glow;
    [SerializeField] Animator anim;
    [SerializeField] float baseIntensity = 1.2f;
    [SerializeField] float amount = 0.25f;
    [SerializeField] float speed = 3f;

    float seed;

    void Awake()
    {
        seed = Random.value * 100f;
        if (anim == null) anim = GetComponent<Animator>();
    }

    void Start()
    {
        if (anim != null)
        {
            int state = anim.GetCurrentAnimatorStateInfo(0).fullPathHash;
            anim.Play(state, 0, Random.value);
        }
    }

    void Update()
    {
        if (glow == null) return;
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        glow.intensity = baseIntensity + (n - 0.5f) * 2f * amount;
    }
}