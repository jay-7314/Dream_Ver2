using UnityEngine;
using TMPro;

public class CastleBarLink : MonoBehaviour
{
    [SerializeField] HealthBarUI bar;
    [SerializeField] TMP_Text nameLabel;
    [SerializeField] string castleName = "적의 성";

    void Start()
    {
        if (bar == null)
        {
            Debug.LogWarning(name + ": Bar가 비어 있어요");
            return;
        }

        bar.gameObject.SetActive(true);
        bar.Setup(GetComponent<Health>());

        if (nameLabel != null) nameLabel.text = LocTr.Of(castleName);
    }
}