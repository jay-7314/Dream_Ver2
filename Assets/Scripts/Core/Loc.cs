using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// 키로 글자를 요청하면 현재 언어의 글자를 돌려주는 도구
public static class Loc
{
    const string PrefKey = "lang";

    // 0 = 한국어, 1 = 영어
    public static event Action OnChanged;

    static Dictionary<string, string[]> table;
    static int langIndex = -1;

    public static int LangIndex
    {
        get
        {
            Init();
            return langIndex;
        }
    }

    static void Init()
    {
        if (table != null) return;

        Load();

        int saved = PlayerPrefs.GetInt(PrefKey, -1);
        if (saved >= 0)
        {
            langIndex = saved;
        }
        else
        {
            // 저장된 선택이 없으면 기기 언어로 정한다
            langIndex = Application.systemLanguage == SystemLanguage.Korean ? 0 : 1;
        }
    }

    static void Load()
    {
        table = new Dictionary<string, string[]>();

        TextAsset asset = Resources.Load<TextAsset>("loc");
        if (asset == null)
        {
            Debug.LogError("[Loc] Resources/loc.csv 파일을 찾을 수 없습니다.");
            return;
        }

        string text = asset.text.Replace("\uFEFF", "");
        string[] lines = text.Split('\n');

        // 0번째 줄은 항목 이름이라 건너뛴다
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            if (line.Trim().Length == 0) continue;

            List<string> cols = ParseLine(line);
            if (cols.Count < 3) continue;

            string key = cols[0].Trim();
            string ko = cols[1].Replace("\\n", "\n");
            string en = cols[2].Replace("\\n", "\n");

            table[key] = new string[] { ko, en };
        }
    }

    // 쉼표로 나누되, 큰따옴표 안의 쉼표는 나누지 않는다
    static List<string> ParseLine(string line)
    {
        List<string> result = new List<string>();
        StringBuilder sb = new StringBuilder();
        bool inQuote = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                // "" 는 따옴표 글자 하나
                if (inQuote && i + 1 < line.Length && line[i + 1] == '"')
                {
                    sb.Append('"');
                    i++;
                }
                else
                {
                    inQuote = !inQuote;
                }
            }
            else if (c == ',' && !inQuote)
            {
                result.Add(sb.ToString());
                sb.Length = 0;
            }
            else
            {
                sb.Append(c);
            }
        }

        result.Add(sb.ToString());
        return result;
    }

    public static string Get(string key)
    {
        Init();

        string[] row;
        if (!table.TryGetValue(key, out row))
        {
            return key; // 표에 없으면 키가 그대로 보여서 빠진 곳을 찾기 쉽다
        }

        string value = row[langIndex];
        if (string.IsNullOrEmpty(value)) value = row[0]; // 번역이 비었으면 한국어
        return value;
    }

    // 문구의 {0}, {1} 자리에 값을 넣는다. 예: Loc.Format("shop.gold", 500)
    public static string Format(string key, params object[] args)
    {
        string text = Get(key);

        try
        {
            return string.Format(text, args);
        }
        catch (FormatException)
        {
            Debug.LogWarning("[Loc] 형식이 맞지 않습니다: " + key);
            return text;
        }
    }

    public static void SetLanguage(int index)
    {
        Init();
        langIndex = index;
        PlayerPrefs.SetInt(PrefKey, index);
        PlayerPrefs.Save();

        if (OnChanged != null) OnChanged();
    }
}