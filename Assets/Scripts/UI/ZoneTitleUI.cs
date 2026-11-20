using System.Collections;
using TMPro;
using UnityEngine;

public class ZoneTitleUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] float showTime = 1.5f;

    private void Awake()
    {
        label.gameObject.SetActive(false);
    }

    public IEnumerator Show(string title)
    {
        label.text = title;
        label.gameObject.SetActive(true);
        yield return CoroutineData.GetWaitForSeconds(showTime);
        label.gameObject.SetActive(false);
    }
}
