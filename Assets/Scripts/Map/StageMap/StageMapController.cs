using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StageMapController : MonoBehaviour
{
    [SerializeField] StageNode[] nodes;
    [SerializeField] TMP_Text titleText;
    [SerializeField] Button enterButton;

    [Header("플레이어 마커")]
    [SerializeField] MapPlayerMarker marker;
    [SerializeField] CharacterData[] characters;
    [SerializeField] float moveSpeed = 700f;
    [SerializeField] Vector2 markerOffset = new Vector2(0f, 70f);

    StageNode selected;
    RectTransform markerRect;
    int currentIndex;
    bool moving;

    void Awake()
    {
        foreach (StageNode node in nodes)
        {
            node.Clicked += OnNodeClicked;
        }
        enterButton.onClick.AddListener(OnEnterPressed);
        enterButton.gameObject.SetActive(false);
        markerRect = marker.GetComponent<RectTransform>();
    }

    void Start()
    {
        int index = Mathf.Clamp(SaveData.SelectedCharacter, 0, characters.Length - 1);
        marker.Setup(characters[index]);

        currentIndex = 0;
        markerRect.anchoredPosition = NodePosition(0);

        selected = nodes[0];
        selected.SetSelected(true);
        ShowResult(selected);
    }

    void OnDestroy()
    {
        foreach (StageNode node in nodes)
        {
            if (node != null) node.Clicked -= OnNodeClicked;
        }
    }

    Vector2 NodePosition(int index)
    {
        RectTransform rt = (RectTransform)nodes[index].transform;
        return rt.anchoredPosition + markerOffset;
    }

    void OnNodeClicked(StageNode node)
    {
        if (moving) return;

        if (selected != null) selected.SetSelected(false);
        selected = node;
        selected.SetSelected(true);

        enterButton.gameObject.SetActive(false);
        int target = System.Array.IndexOf(nodes, node);
        StartCoroutine(MoveRoutine(target));
    }

    IEnumerator MoveRoutine(int target)
    {
        moving = true;
        titleText.text = "이동 중...";

        if (target != currentIndex)
        {
            marker.SetMoving(true);
            int step = target > currentIndex ? 1 : -1;

            while (currentIndex != target)
            {
                int next = currentIndex + step;
                Vector2 dest = NodePosition(next);

                while (Vector2.Distance(markerRect.anchoredPosition, dest) > 0.1f)
                {
                    Vector2 pos = markerRect.anchoredPosition;
                    marker.Face(dest.x - pos.x);
                    markerRect.anchoredPosition = Vector2.MoveTowards(pos, dest, moveSpeed * Time.deltaTime);
                    yield return null;
                }

                markerRect.anchoredPosition = dest;
                currentIndex = next;
            }

            marker.SetMoving(false);
        }

        moving = false;
        ShowResult(nodes[target]);
    }

    void ShowResult(StageNode node)
    {
        if (node.IsReady)
        {
            titleText.text = node.StageTitle + "\n해당 스테이지로 이동합니다.";
            enterButton.gameObject.SetActive(true);
        }
        else
        {
            titleText.text = node.StageTitle + "\n준비 중입니다.";
            enterButton.gameObject.SetActive(false);
        }
    }

    void OnEnterPressed()
    {
        if (selected == null || !selected.IsReady) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(selected.SceneName);
    }
}