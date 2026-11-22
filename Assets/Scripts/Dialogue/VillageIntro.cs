using System.Collections;
using UnityEngine;

public class VillageIntro : MonoBehaviour
{
    [SerializeField] DialogueUI dialogue;
    [SerializeField] float delay = 1f;

    IEnumerator Start()
    {
        // 플레이어가 떨어지는 걸 잠깐 보여 준 뒤에 시작한다.
        yield return new WaitForSeconds(delay);

        if (SaveData.IntroSeen) yield break;
        if (dialogue == null) yield break;

        if (dialogue.PlayById("village_intro"))
        {
            SaveData.SetIntroSeen();
        }
    }
}