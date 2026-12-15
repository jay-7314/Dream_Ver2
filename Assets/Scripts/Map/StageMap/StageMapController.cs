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
    [SerializeField] GameObject infoPanel;

    [Header("플레이어 마커")]
    [SerializeField] MapPlayerMarker marker;
    [SerializeField] CharacterData[] characters;
    [SerializeField] float moveSpeed = 700f;
    [SerializeField] Vector2 markerOffset = new Vector2(0f, 70f);

    StageNode selected;
    RectTransform markerRect;
    int currentIndex;
    bool moving;
    bool infoReady;
    bool initialized;

    void Awake()
    {
        foreach (StageNode node in nodes)
        {
            node.Clicked += OnNodeClicked;
        }
        enterButton.onClick.AddListener(OnEnterPressed);
        enterButton.gameObject.SetActive(false);
        if (infoPanel != null) infoPanel.SetActive(false);
        markerRect = marker.GetComponent<RectTransform>();
    }

    void Start()
    {
        Init();
    }

    void Init()
    {
        if (initialized) return;
        initialized = true;

        int index = Mathf.Clamp(SaveData.SelectedCharacter, 0, characters.Length - 1);
        marker.Setup(characters[index]);

        currentIndex = 0;
        markerRect.anchoredPosition = NodePosition(0);

        selected = nodes[0];
        selected.SetSelected(true);
    }

    void OnDestroy()
    {
        foreach (StageNode node in nodes)
        {
            if (node != null) node.Clicked -= OnNodeClicked;
        }
    }

    // 대사가 끝났을 때(또는 대사가 없을 때) 안내창을 켠다
    public void ShowInfo()
    {
        Init();

        if (infoReady) return;
        infoReady = true;

        if (infoPanel != null) infoPanel.SetActive(true);
        ShowResult(selected);
    }

    Vector2 NodePosition(int index)
    {
        RectTransform rt = (RectTransform)nodes[index].transform;
        return rt.anchoredPosition + markerOffset;
    }

    void OnNodeClicked(StageNode node)
    {
        if (!infoReady) return;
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
        titleText.text = Loc.Get("map.moving");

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
            titleText.text = node.StageTitle + "\n" + Loc.Get("map.go");
            enterButton.gameObject.SetActive(true);
        }
        else
        {
            titleText.text = node.StageTitle + "\n" + Loc.Get("map.soon");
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