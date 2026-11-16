using UnityEngine;

public class BossBarLink : MonoBehaviour
{
    [SerializeField] GameObject bar;

    private void OnEnable()
    {
        bar.SetActive(true);
    }

    public void Hide()
    {
        bar.SetActive(false);
    }
}
