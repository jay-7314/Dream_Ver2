using UnityEngine;
using UnityEngine.UI;

public class MapPlayerMarker : MonoBehaviour
{
    [SerializeField] float frameRate = 10f;

    Image image;
    CharacterData data;
    bool moving;
    float timer;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.preserveAspect = true;
    }

    public void Setup(CharacterData characterData)
    {
        data = characterData;
        ShowIdle();
    }

    public void SetMoving(bool value)
    {
        if (moving == value) return;
        moving = value;
        timer = 0f;
        if(!moving) ShowIdle();
    }

    public void Face(float dirX)
    {
        if (Mathf.Abs(dirX) < 0.01f) return;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (dirX < 0f ? -1f : 1f);
        transform.localScale = s;
    }

    private void Update()
    {
        if (!moving || data == null) return;
        Sprite[] frames = data.mapRunFrames;
        if(frames == null || frames.Length == 0) return;

        timer += Time.deltaTime;
        int index = (int)(timer * frameRate) % frames.Length;
        image.sprite = frames[index];
    }
    void ShowIdle()
    {
        if(data!= null && data.mapIdle != null) image.sprite = data.mapIdle;
    }
}
