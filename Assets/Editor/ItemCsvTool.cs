using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ItemCsvTool
{
    const string ExportPath = "Assets/Data/Sheets/items.csv";

    static readonly string[] Headers =
    {
        "itemId", "displayName", "description", "type", "equipSlot", "weaponKind",
        "grade", "price", "maxStack", "healRatio", "attackBonus", "defenseBonus"
    };

    // ---------- 내보내기 ----------
    [MenuItem("Tools/Items/Export Items To CSV")]
    static void Export()
    {
        List<ItemData> items = LoadAllItems();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(string.Join(",", Headers));

        foreach (ItemData item in items)
        {
            string[] cells =
            {
                item.itemId,
                item.displayName,
                item.description,
                item.type.ToString(),
                item.equipSlot.ToString(),
                item.weaponKind.ToString(),
                item.grade.ToString(),
                item.price.ToString(),
                item.maxStack.ToString(),
                item.healRatio.ToString("0.###", CultureInfo.InvariantCulture),
                item.attackBonus.ToString(),
                item.defenseBonus.ToString()
            };

            sb.AppendLine(string.Join(",", cells.Select(Escape)));
        }

        Directory.CreateDirectory(Path.GetDirectoryName(ExportPath));
        File.WriteAllText(ExportPath, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();

        Object file = AssetDatabase.LoadAssetAtPath<TextAsset>(ExportPath);
        Selection.activeObject = file;
        EditorGUIUtility.PingObject(file);

        Debug.Log("아이템 " + items.Count + "개를 내보냈습니다: " + ExportPath);
    }

    // ---------- 불러오기 ----------
    [MenuItem("Tools/Items/Import Items From Selected CSV")]
    static void Import()
    {
        TextAsset csv = Selection.activeObject as TextAsset;
        if (csv == null)
        {
            Debug.LogError("Project 창에서 CSV 파일을 먼저 선택해 주세요.");
            return;
        }

        string text = ReadText(AssetDatabase.GetAssetPath(csv));
        if (text == null) return;

        List<List<string>> rows = ParseCsv(text);

        if (rows.Count < 2)
        {
            Debug.LogError("CSV에 데이터 줄이 없습니다.");
            return;
        }

        Dictionary<string, int> col = new Dictionary<string, int>();
        for (int i = 0; i < rows[0].Count; i++)
            col[rows[0][i].Trim()] = i;

        if (!col.ContainsKey("itemId"))
        {
            Debug.LogError("itemId 열이 없습니다. 첫 줄(제목 줄)을 확인해 주세요.");
            return;
        }

        Dictionary<string, ItemData> byId = new Dictionary<string, ItemData>();
        foreach (ItemData item in LoadAllItems())
            byId[item.itemId] = item;

        int changedAssets = 0;
        int changedValues = 0;
        int unknown = 0;

        for (int r = 1; r < rows.Count; r++)
        {
            List<string> row = rows[r];
            string id = Get(row, col, "itemId");

            if (string.IsNullOrWhiteSpace(id)) continue;

            if (!byId.TryGetValue(id.Trim(), out ItemData item))
            {
                Debug.LogWarning("없는 itemId라서 건너뜀: " + id);
                unknown++;
                continue;
            }

            int changed = 0;

            string name = Get(row, col, "displayName");
            if (!string.IsNullOrWhiteSpace(name) && name != item.displayName)
            {
                item.displayName = name;
                changed++;
            }

            string desc = Get(row, col, "description");
            if (desc != null && desc != item.description)
            {
                item.description = desc;
                changed++;
            }

            if (TrySetInt(Get(row, col, "price"), ref item.price)) changed++;
            if (TrySetInt(Get(row, col, "maxStack"), ref item.maxStack)) changed++;
            if (TrySetInt(Get(row, col, "attackBonus"), ref item.attackBonus)) changed++;
            if (TrySetInt(Get(row, col, "defenseBonus"), ref item.defenseBonus)) changed++;
            if (TrySetRatio(Get(row, col, "healRatio"), ref item.healRatio)) changed++;

            if (changed > 0)
            {
                EditorUtility.SetDirty(item);
                changedAssets++;
                changedValues += changed;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("불러오기 완료: 에셋 " + changedAssets + "개, 값 " + changedValues
            + "개 변경, 없는 id " + unknown + "개 건너뜀");
    }

    // ---------- 도우미 ----------
    static string ReadText(string assetPath)
    {
        byte[] bytes = File.ReadAllBytes(assetPath);

        try
        {
            return new UTF8Encoding(false, true).GetString(bytes).TrimStart('\uFEFF');
        }
        catch (System.Exception)
        {
            try
            {
                Debug.LogWarning("UTF-8이 아니라서 한국어 기본 인코딩(CP949)으로 읽습니다.");
                return Encoding.GetEncoding(949).GetString(bytes);
            }
            catch (System.Exception e)
            {
                Debug.LogError("파일 인코딩을 읽지 못했습니다: " + e.Message);
                return null;
            }
        }
    }

    static List<ItemData> LoadAllItems()
    {
        return AssetDatabase.FindAssets("t:ItemData")
            .Select(g => AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(item => item != null)
            .OrderBy(item => item.type)
            .ThenBy(item => item.equipSlot)
            .ThenBy(item => item.itemId)
            .ToList();
    }

    static string Get(List<string> row, Dictionary<string, int> col, string name)
    {
        if (!col.TryGetValue(name, out int index)) return null;
        if (index >= row.Count) return null;
        return row[index];
    }

    static bool TrySetInt(string cell, ref int target)
    {
        if (string.IsNullOrWhiteSpace(cell)) return false;

        if (!int.TryParse(cell.Trim(), NumberStyles.Integer | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out int value))
        {
            Debug.LogWarning("숫자로 읽지 못해 건너뜀: " + cell);
            return false;
        }

        if (value == target) return false;

        target = value;
        return true;
    }

    static bool TrySetRatio(string cell, ref float target)
    {
        if (string.IsNullOrWhiteSpace(cell)) return false;

        string trimmed = cell.Trim();
        bool percent = trimmed.EndsWith("%");
        if (percent) trimmed = trimmed.TrimEnd('%');

        if (!float.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
        {
            Debug.LogWarning("숫자로 읽지 못해 건너뜀: " + cell);
            return false;
        }

        if (percent) value /= 100f;
        value = Mathf.Clamp01(value);

        if (Mathf.Approximately(value, target)) return false;

        target = value;
        return true;
    }

    static string Escape(string text)
    {
        if (text == null) return "";

        if (text.Contains(",") || text.Contains("\"") || text.Contains("\n") || text.Contains("\r"))
            return "\"" + text.Replace("\"", "\"\"") + "\"";

        return text;
    }

    static List<List<string>> ParseCsv(string text)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        StringBuilder field = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                row.Add(field.ToString());
                field.Length = 0;
            }
            else if (c == '\n')
            {
                row.Add(field.ToString());
                field.Length = 0;
                rows.Add(row);
                row = new List<string>();
            }
            else if (c != '\r')
            {
                field.Append(c);
            }
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            rows.Add(row);
        }

        return rows;
    }
}