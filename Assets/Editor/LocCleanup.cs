using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 잘못 붙은 LocalizedText를 모든 씬과 프리팹에서 지우고, loc.csv의 해당 줄도 지운다
public static class LocCleanup
{
    const string CsvPath = "Assets/Resources/loc.csv";

    // 코드가 실행 중에 글자를 정하는 곳이라 LocalizedText가 있으면 안 된다
    static readonly string[] RemoveKeys = new string[]
    {
        "Stage1.ClearDialougeCanvas.DialoguePanel.Text__TMP_",
        "Village.ShopCanvas.SkillPanel.MessageText",
        "Title.TitleCanvas.SlotPanel.HeaderText",
        "SystemCanvas.SystemCanvas.SlotPanel.HeaderText",
        "SystemCanvas.SystemCanvas.ConfirmPanel.MessageText",
        "SystemCanvas.SystemCanvas.ConfirmPanel.YesButton.Text__TMP_",
        "StageMap.MapCanvas.PromptText"
    };

    [MenuItem("Tools/Loc/3. 잘못 붙은 연결 제거")]
    static void Run()
    {
        bool ok = EditorUtility.DisplayDialog(
            "연결 제거",
            "자리표시 글자에 잘못 붙은 LocalizedText를 지우고 loc.csv에서 해당 줄을 삭제합니다.\n먼저 Git 커밋을 하셨나요?",
            "실행", "취소");
        if (!ok) return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        HashSet<string> removeSet = new HashSet<string>(RemoveKeys);
        int removed = 0;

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
                int n = RemoveFrom(roots[r], removeSet, true);
                if (n > 0)
                {
                    removed += n;
                    changed = true;
                }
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

            int n = RemoveFrom(root, removeSet, false);
            if (n > 0)
            {
                removed += n;
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }

            PrefabUtility.UnloadPrefabContents(root);
        }

        int removedRows = RemoveCsvRows(removeSet);

        Debug.Log("[LocCleanup] 지운 LocalizedText " + removed + "개 / 지운 표 줄 " + removedRows + "개");
    }

    static int RemoveFrom(GameObject root, HashSet<string> removeSet, bool inScene)
    {
        int count = 0;
        LocalizedText[] list = root.GetComponentsInChildren<LocalizedText>(true);

        for (int i = 0; i < list.Length; i++)
        {
            LocalizedText lt = list[i];
            if (!removeSet.Contains(lt.key)) continue;

            // 씬의 프리팹 인스턴스에 속한 것은 프리팹 원본에서 처리한다
            if (inScene && PrefabUtility.IsPartOfPrefabInstance(lt.gameObject)) continue;

            Object.DestroyImmediate(lt);
            count++;
        }

        return count;
    }

    static int RemoveCsvRows(HashSet<string> removeSet)
    {
        if (!File.Exists(CsvPath)) return 0;

        string text = File.ReadAllText(CsvPath, Encoding.UTF8).Replace("﻿", "");
        string[] lines = text.Split('\n');

        List<string> kept = new List<string>();
        int removedRows = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            if (line.Trim().Length == 0) continue;

            int comma = line.IndexOf(',');
            string key = comma > 0 ? line.Substring(0, comma) : line;

            if (i > 0 && removeSet.Contains(key))
            {
                removedRows++;
                continue;
            }

            kept.Add(line);
        }

        File.WriteAllText(CsvPath, string.Join("\r\n", kept.ToArray()) + "\r\n", new UTF8Encoding(false));
        AssetDatabase.ImportAsset(CsvPath);

        return removedRows;
    }
}
