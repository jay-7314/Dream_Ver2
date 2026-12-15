using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 씬과 프리팹의 한글 TextMeshPro를 찾아 loc.csv에 모으고, LocalizedText를 붙인다
public static class LocExtractor
{
    const string CsvPath = "Assets/Resources/loc.csv";

    class Row
    {
        public string key;
        public string ko;
        public string en;
    }

    // 코드가 실행 중에 글자를 바꾸는 곳 (경로에 이 글자가 들어 있으면 건너뛴다)
    static readonly string[] SkipPathParts = new string[]
    {
        "DialogueCanvas",
        "SlotList",
        "SkillList",
        "HUDCanvas.SkillButton",
        ".NameText",
        ".DescText",
        ".PriceText",
        ".PointText",
        ".GoldText",
        ".ScoreText",
        ".DeathText",
        ".PotionText",
        ".ItemText",
        "EquipShopPanel.MessageText",
        "InfoPanel.TraitText",
        "InfoPanel.StoryText",
        "LanguagePanel"
    };

    // 한국어 → 영어 (새 키를 만들 때 English 열을 채운다)
    static readonly Dictionary<string, string> Translations = new Dictionary<string, string>
    {
        { "능력치", "Stats" },
        { "닫기", "Close" },
        { "다시하기", "Retry" },
        { "마을", "Village" },
        { "광고 보고 골드 2배", "Watch Ad: 2x Gold" },
        { "성이 무너졌다!", "The castle has fallen!" },
        { "다시 도전", "Try Again" },
        { "스테이지를 선택하세요", "Select a stage" },
        { "입장", "Enter" },
        { "마을로", "To Village" },
        { "이 캐릭터로 시작", "Start with this character" },
        { "뒤로", "Back" },
        { "불러올 슬롯 선택", "Select a slot to load" },
        { "상점", "Shop" },
        { "구매", "Buy" },
        { "장비 상점", "Equipment Shop" },
        { "무기", "Weapon" },
        { "헬멧", "Helmet" },
        { "갑옷", "Armor" },
        { "바지", "Pants" },
        { "부츠", "Boots" },
        { "반지", "Ring" },
        { "목걸이", "Necklace" },
        { "메뉴", "Menu" },
        { "장비", "Equipment" },
        { "해제", "Unequip" },
        { "가방", "Bag" },
        { "장착", "Equip" },
        { "계속하기", "Resume" },
        { "타이틀", "Title" },
        { "저장하기", "Save" },
        { "저장 슬롯 선택", "Select a save slot" },
        { "저장되지 않았습니다.\n그래도 나가시겠어요?", "Your progress is not saved.\nLeave anyway?" },
        { "나가기", "Leave" },
        { "취소", "Cancel" },
        { "시작하기", "Start" },
        { "불러오기", "Load" },
        { "언어", "Language" }
    };

    static List<Row> rows;
    static Dictionary<string, Row> byKey;
    static Dictionary<string, Row> byKo;

    static int foundCount;
    static int newKeyCount;
    static int skippedPrefabInstance;
    static int skippedDynamic;

    [MenuItem("Tools/Loc/1. 미리보기 (바꾸지 않음)")]
    static void Preview()
    {
        Run(false);
    }

    [MenuItem("Tools/Loc/2. 씬 글자 추출 실행")]
    static void Apply()
    {
        bool ok = EditorUtility.DisplayDialog(
            "씬 글자 추출",
            "씬과 프리팹을 실제로 수정하고 loc.csv를 갱신합니다.\n먼저 Git 커밋을 해 두셨나요?",
            "실행", "취소");
        if (!ok) return;

        Run(true);
    }

    static void Run(bool apply)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        LoadCsv();
        foundCount = 0;
        newKeyCount = 0;
        skippedPrefabInstance = 0;
        skippedDynamic = 0;

        StringBuilder report = new StringBuilder();
        StringBuilder skipReport = new StringBuilder();

        // 씬
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new string[] { "Assets/Scenes" });
        for (int i = 0; i < sceneGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(sceneGuids[i]);
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            bool changed = false;
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (ProcessRoot(roots[r], scene.name, true, apply, report, skipReport)) changed = true;
            }

            if (changed)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }

        // 프리팹
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/Prefabs" });
        for (int i = 0; i < prefabGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(prefabGuids[i]);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            bool changed = ProcessRoot(root, Path.GetFileNameWithoutExtension(path), false, apply, report, skipReport);
            if (changed) PrefabUtility.SaveAsPrefabAsset(root, path);

            PrefabUtility.UnloadPrefabContents(root);
        }

        if (apply)
        {
            FillEnglish();
            SaveCsv();
        }

        // 보고서는 Git에 들어가지 않는 Library 폴더에 저장한다
        report.AppendLine();
        report.AppendLine("===== 코드에서 바뀌는 글자라 건너뜀 (나중에 코드에서 Loc.Get으로 바꿀 목록) =====");
        report.Append(skipReport.ToString());

        string reportPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/LocReport.txt"));
        File.WriteAllText(reportPath, report.ToString(), new UTF8Encoding(false));

        string mode = apply ? "[실행]" : "[미리보기]";
        Debug.Log("[LocExtractor] " + mode + " 연결할 글자 " + foundCount + "개 / 새 키 " + newKeyCount
            + "개 / 코드에서 바뀌어 건너뜀 " + skippedDynamic
            + "개 / 프리팹 인스턴스라 건너뜀 " + skippedPrefabInstance + "개\n보고서: " + reportPath);
    }

    static bool ProcessRoot(GameObject root, string owner, bool inScene, bool apply, StringBuilder report, StringBuilder skipReport)
    {
        bool changed = false;
        TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);

        for (int i = 0; i < texts.Length; i++)
        {
            TMP_Text t = texts[i];

            if (!HasHangul(t.text)) continue;
            if (t.GetComponent<LocalizedText>() != null) continue;

            // 씬에 놓인 프리팹 인스턴스는 프리팹 쪽에서 처리하므로 건너뛴다
            if (inScene && PrefabUtility.IsPartOfPrefabInstance(t.gameObject))
            {
                skippedPrefabInstance++;
                continue;
            }

            string ko = t.text.Replace("\r", "");
            string hierarchyPath = PathOf(owner, t.transform);

            // 코드가 실행 중에 바꾸는 글자는 건너뛴다
            if (ShouldSkip(hierarchyPath, ko))
            {
                skippedDynamic++;
                skipReport.AppendLine(owner + " | " + hierarchyPath + " | " + ko.Replace("\n", "\\n"));
                continue;
            }

            foundCount++;

            Row row;
            bool isNew = false;
            if (!byKo.TryGetValue(ko, out row))
            {
                row = new Row();
                row.key = MakeKey(hierarchyPath);
                row.ko = ko;
                row.en = "";
                rows.Add(row);
                byKey[row.key] = row;
                byKo[ko] = row;
                newKeyCount++;
                isNew = true;
            }

            report.AppendLine(owner + " | " + row.key + (isNew ? " (새 키)" : " (기존 키)") + " | " + ko.Replace("\n", "\\n"));

            if (apply)
            {
                LocalizedText lt = t.gameObject.AddComponent<LocalizedText>();
                lt.key = row.key;
                EditorUtility.SetDirty(t.gameObject);
                changed = true;
            }
        }

        return changed;
    }

    static bool ShouldSkip(string hierarchyPath, string ko)
    {
        if (ko == "한국어") return true;

        for (int i = 0; i < SkipPathParts.Length; i++)
        {
            if (hierarchyPath.Contains(SkipPathParts[i])) return true;
        }
        return false;
    }

    static void FillEnglish()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            Row row = rows[i];
            if (!string.IsNullOrEmpty(row.en)) continue;

            string en;
            if (Translations.TryGetValue(row.ko, out en)) row.en = en;
        }
    }

    static bool HasHangul(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c >= 0xAC00 && c <= 0xD7A3) return true;
        }
        return false;
    }

    static string PathOf(string owner, Transform tr)
    {
        List<string> names = new List<string>();
        Transform cur = tr;
        while (cur != null)
        {
            names.Add(cur.name);
            cur = cur.parent;
        }
        names.Reverse();

        return owner + "." + string.Join(".", names.ToArray());
    }

    static string MakeKey(string raw)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if (char.IsLetterOrDigit(c) || c == '_' || c == '.') sb.Append(c);
            else sb.Append('_');
        }

        string key = sb.ToString();
        string unique = key;
        int n = 2;
        while (byKey.ContainsKey(unique))
        {
            unique = key + "_" + n;
            n++;
        }
        return unique;
    }

    static void LoadCsv()
    {
        rows = new List<Row>();
        byKey = new Dictionary<string, Row>();
        byKo = new Dictionary<string, Row>();

        if (!File.Exists(CsvPath)) return;

        string text = File.ReadAllText(CsvPath, Encoding.UTF8).Replace("\uFEFF", "");
        string[] lines = text.Split('\n');

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            if (line.Trim().Length == 0) continue;

            List<string> cols = ParseLine(line);
            if (cols.Count < 3) continue;

            Row row = new Row();
            row.key = cols[0].Trim();
            row.ko = cols[1].Replace("\\n", "\n");
            row.en = cols[2].Replace("\\n", "\n");

            rows.Add(row);
            byKey[row.key] = row;
            if (!byKo.ContainsKey(row.ko)) byKo[row.ko] = row;
        }
    }

    static void SaveCsv()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("key,ko,en\r\n");

        for (int i = 0; i < rows.Count; i++)
        {
            Row row = rows[i];
            sb.Append(Escape(row.key)).Append(',')
              .Append(Escape(row.ko.Replace("\n", "\\n"))).Append(',')
              .Append(Escape(row.en.Replace("\n", "\\n"))).Append("\r\n");
        }

        File.WriteAllText(CsvPath, sb.ToString(), new UTF8Encoding(false));
        AssetDatabase.ImportAsset(CsvPath);
    }

    static string Escape(string s)
    {
        if (s.IndexOf(',') >= 0 || s.IndexOf('"') >= 0)
        {
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
        return s;
    }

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
}