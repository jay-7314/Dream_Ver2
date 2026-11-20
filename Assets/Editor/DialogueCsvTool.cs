using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class DialogueCsvTool
{
    const string TablePath = "Assets/Data/Dialogue/DialogueTable.asset";

    [MenuItem("Tools/Dialogue/Import From Selected CSV")]
    static void Import()
    {
        TextAsset csv = Selection.activeObject as TextAsset;
        if (csv == null)
        {
            Debug.LogError("Project 창에서 CSV 파일을 먼저 선택하세요.");
            return;
        }

        string text = ReadText(AssetDatabase.GetAssetPath(csv));
        List<List<string>> rows = ParseCsv(text);
        if (rows.Count < 2)
        {
            Debug.LogError("CSV에 내용이 없습니다.");
            return;
        }

        Dictionary<string, int> col = new Dictionary<string, int>();
        for (int i = 0; i < rows[0].Count; i++)
        {
            col[rows[0][i].Trim().ToLower()] = i;
        }

        string[] need = { "dialogueid", "side", "speaker", "character", "text" };
        foreach (string name in need)
        {
            if (!col.ContainsKey(name))
            {
                Debug.LogError("열이 없습니다: " + name);
                return;
            }
        }

        List<DialogueEntry> list = new List<DialogueEntry>();
        for (int r = 1; r < rows.Count; r++)
        {
            List<string> row = rows[r];
            string id = Get(row, col["dialogueid"]).Trim();
            if (id == "") continue;
            if (Get(row, col["text"]).Trim() == "") continue;

            DialogueEntry e = new DialogueEntry();
            e.dialogueId = id;
            e.order = list.Count;
            Enum.TryParse(Get(row, col["side"]).Trim(), true, out e.side);
            e.speaker = Get(row, col["speaker"]).Trim();
            e.character = Get(row, col["character"]).Trim();
            e.text = Get(row, col["text"]);
            list.Add(e);
        }

        DialogueTable table = AssetDatabase.LoadAssetAtPath<DialogueTable>(TablePath);
        if (table == null)
        {
            Debug.LogError("DialogueTable 파일이 없습니다: " + TablePath);
            return;
        }

        table.entries = list.ToArray();
        EditorUtility.SetDirty(table);
        AssetDatabase.SaveAssets();
        Debug.Log("대사 " + list.Count + "줄을 가져왔습니다.");
        Selection.activeObject = table;
    }

    static string Get(List<string> row, int index)
    {
        return index < row.Count ? row[index] : "";
    }

    static string ReadText(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        string text;
        try
        {
            text = new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (Exception)
        {
            text = Encoding.GetEncoding(949).GetString(bytes);
        }
        return text.TrimStart('\uFEFF');
    }

    static List<List<string>> ParseCsv(string text)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        StringBuilder cell = new StringBuilder();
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
                        cell.Append('"');
                        i++;
                    }
                    else inQuotes = false;
                }
                else cell.Append(c);
            }
            else
            {
                if (c == '"') inQuotes = true;
                else if (c == ',')
                {
                    row.Add(cell.ToString());
                    cell.Length = 0;
                }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    row.Add(cell.ToString());
                    cell.Length = 0;
                    rows.Add(row);
                    row = new List<string>();
                }
                else cell.Append(c);
            }
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }
        return rows;
    }
}