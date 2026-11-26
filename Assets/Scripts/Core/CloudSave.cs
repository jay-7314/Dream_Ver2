using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

public static class CloudSave
{
    static DocumentReference Doc(int slot)
    {
        string uid = FirebaseAuth.DefaultInstance.CurrentUser.UserId;

        return FirebaseFirestore.DefaultInstance
            .Collection("users").Document(uid)
            .Collection("slots").Document(slot.ToString());
    }

    static bool LoggedIn()
    {
        return FirebaseAuth.DefaultInstance.CurrentUser != null;
    }

    // ---------- 올리기 ----------
    public static async Task UploadSlot(int slot)
    {
        if (!LoggedIn())
        {
            Debug.LogWarning("[CloudSave] 로그인되지 않아 올리지 못했습니다.");
            return;
        }

        Dictionary<string, object> values = new Dictionary<string, object>();
        foreach (KeyValuePair<string, int> pair in SaveData.ExportSlot(slot))
        {
            values[pair.Key] = pair.Value;
        }

        long savedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        Dictionary<string, object> data = new Dictionary<string, object>
        {
            { "values", values },
            { "bag", InventorySave.GetJson(slot) },
            { "savedAtMs", savedAt },
            { "updatedAt", FieldValue.ServerTimestamp }
        };

        await Doc(slot).SetAsync(data);
        SaveData.SetSavedAt(slot, savedAt);
        Debug.Log("[CloudSave] 슬롯 " + slot + " 업로드 완료");
    }

    // ---------- 내려받기 ----------
    // 서버의 cloudSlot을 내려받아 폰의 localSlot에 덮어쓴다
    public static async Task<bool> DownloadSlot(int cloudSlot, int localSlot)
    {
        if (!LoggedIn())
        {
            Debug.LogWarning("[CloudSave] 로그인되지 않아 받지 못했습니다.");
            return false;
        }

        DocumentSnapshot snap = await Doc(cloudSlot).GetSnapshotAsync();

        if (!snap.Exists)
        {
            Debug.Log("[CloudSave] 서버에 슬롯 " + cloudSlot + " 데이터가 없습니다.");
            return false;
        }

        Apply(snap.ToDictionary(), localSlot);
        Debug.Log("[CloudSave] 서버 슬롯 " + cloudSlot + " → 폰 슬롯 " + localSlot + " 복원 완료");
        return true;
    }

    static void Apply(Dictionary<string, object> data, int localSlot)
    {
        Dictionary<string, int> values = new Dictionary<string, int>();

        if (data.TryGetValue("values", out object raw) && raw is Dictionary<string, object> map)
        {
            foreach (KeyValuePair<string, object> pair in map)
            {
                values[pair.Key] = Convert.ToInt32(pair.Value);
            }
        }

        string bag = "";
        if (data.TryGetValue("bag", out object bagRaw)) bag = bagRaw as string;

        SaveData.ImportSlot(localSlot, values);
        InventorySave.SetJson(localSlot, bag);
        SaveData.SetSavedAt(localSlot, ReadSavedAt(data));
    }

    static long ReadSavedAt(Dictionary<string, object> data)
    {
        if (data.TryGetValue("savedAtMs", out object value) && value != null)
        {
            return Convert.ToInt64(value);
        }
        return 0;
    }

    // ---------- 앱을 켤 때 서버와 폰 맞추기 ----------
    public static async Task SyncAll()
    {
        if (!LoggedIn()) return;

        for (int slot = 0; slot < SaveData.SlotCount; slot++)
        {
            try
            {
                await SyncSlot(slot);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CloudSave] 슬롯 " + slot + " 맞추기 실패: " + e.Message);
            }
        }
    }

    static async Task SyncSlot(int slot)
    {
        DocumentSnapshot snap = await Doc(slot).GetSnapshotAsync();
        bool localHas = SaveData.HasSlot(slot);

        if (!snap.Exists)
        {
            if (localHas)
            {
                Debug.Log("[CloudSave] 슬롯 " + slot + " : 서버에 없음 → 올림");
                await UploadSlot(slot);
            }
            return;
        }

        Dictionary<string, object> data = snap.ToDictionary();

        if (!localHas)
        {
            Debug.Log("[CloudSave] 슬롯 " + slot + " : 폰에 없음 → 내려받음");
            Apply(data, slot);
            return;
        }

        long serverTime = ReadSavedAt(data);
        long localTime = SaveData.GetSavedAt(slot);

        if (localTime > 0 && serverTime > localTime)
        {
            Debug.Log("[CloudSave] 슬롯 " + slot + " : 서버가 더 최근 → 내려받음");
            Apply(data, slot);
        }
        else
        {
            Debug.Log("[CloudSave] 슬롯 " + slot + " : 폰 기준 → 올림");
            await UploadSlot(slot);
        }
    }
}