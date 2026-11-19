using UnityEngine;

public static class InventorySave
{
    static string Key(int slot)
    {
        return $"Slot{slot}_Bag";
    }

    public static Bag Load(int slot)
    {
        string json = PlayerPrefs.GetString(Key(slot),"");
        if (string.IsNullOrEmpty(json))
        {
            return new Bag();
        }

        Bag bag = JsonUtility.FromJson<Bag>(json);
        bag.EnsureValid();
        return bag;
    }

    public static void Save(int slot, Bag bag)
    {
        PlayerPrefs.SetString(Key(slot), JsonUtility.ToJson(bag));
        PlayerPrefs.Save();
    }

    public static void Delete(int slot)
    {
        PlayerPrefs.DeleteKey(Key(slot));
    }

    public static void Copy(int from, int to)
    {
        string json = PlayerPrefs.GetString(Key(from), "");
        if (string.IsNullOrEmpty(json))
        {
            PlayerPrefs.DeleteKey(Key(to));
        }
        else
        {
            PlayerPrefs.SetString(Key(to), json);
        }
    }
}