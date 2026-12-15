using TMPro;
using UnityEngine;

public class StatWindowUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI pointText;
    [SerializeField] TextMeshProUGUI healthValue;
    [SerializeField] TextMeshProUGUI attackValue;
    [SerializeField] TextMeshProUGUI defenseValue;
    [SerializeField] Health playerHealth;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        pointText.text = Loc.Format("stat.points", SaveData.StatPoints);
        healthValue.text = SaveData.GetStat(StatType.Health).ToString();
        attackValue.text = SaveData.GetStat(StatType.Attack).ToString();
        defenseValue.text = SaveData.GetStat(StatType.Defense).ToString();
    }

    public void OnPlusHealth()
    {
        Spend(StatType.Health);
    }

    public void OnPlusAttack()
    {
        Spend(StatType.Attack);
    }

    public void OnPlusDefense()
    {
        Spend(StatType.Defense);
    }

    void Spend(StatType type)
    {
        if (!SaveData.SpendStatPoint(type)) return;

        if (type == StatType.Health)
        {
            playerHealth.AddMaxHealth(SaveData.HealthPerPoint);
        }
        Refresh();
    }
}