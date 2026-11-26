using UnityEngine;

public class CloudSaveTest : MonoBehaviour
{
    [SerializeField] int slot = 0;
    [SerializeField] int testLocalSlot = 4;

    [ContextMenu("Upload Slot")]
    async void UploadSlot()
    {
        try
        {
            await CloudSave.UploadSlot(slot);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[CloudSave] 오류: " + e.Message);
        }
    }

    [ContextMenu("Download To Test Slot")]
    async void DownloadToTestSlot()
    {
        if (SaveData.HasSlot(testLocalSlot))
        {
            Debug.LogWarning("[CloudSave] 폰 슬롯 " + testLocalSlot + "에 데이터가 있어 중단합니다. 빈 슬롯 번호로 바꿔 주세요.");
            return;
        }

        try
        {
            bool ok = await CloudSave.DownloadSlot(slot, testLocalSlot);
            if (!ok) return;

            Debug.Log("[CloudSave] 시험 슬롯 " + testLocalSlot
                + " : 골드 " + SaveData.GetGold(testLocalSlot)
                + " / 클리어 " + SaveData.GetClearCount(testLocalSlot));
        }
        catch (System.Exception e)
        {
            Debug.LogError("[CloudSave] 오류: " + e.Message);
        }
    }
    [ContextMenu("Delete Test Slot (local only)")]
    void DeleteTestSlot()
    {
        SaveData.DeleteSlot(testLocalSlot);
        Debug.Log("[CloudSave] 폰의 시험 슬롯 " + testLocalSlot + " 삭제");
    }
}