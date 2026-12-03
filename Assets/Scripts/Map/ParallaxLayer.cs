using UnityEngine;

[DefaultExecutionOrder(200)]
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] SpriteRenderer template;
    [SerializeField] float parallax = 0.5f;
    [SerializeField] float autoScroll = 0.5f;

    Camera cam;
    SpriteRenderer[] tiles;
    float tileWidth;
    float scroll;
    bool baseFlip;
    float tileY;
    float tileZ;

    void Start()
    {
        cam = Camera.main;
        tileWidth = template.sprite.bounds.size.x * Mathf.Abs(template.transform.lossyScale.x);
        baseFlip = template.flipX;
        tileY = template.transform.position.y;
        tileZ = template.transform.position.z;

        float viewWidth = cam.orthographicSize * 2f * cam.aspect;
        int count = Mathf.CeilToInt(viewWidth / tileWidth) + 9;
        tiles = new SpriteRenderer[count];

        for (int i = 0; i < count; i++)
        {
            tiles[i] = Instantiate(template, transform);
        }
        template.enabled = false;
    }

    void LateUpdate()
    {
        float camX = cam.transform.position.x;
        scroll = Mathf.Repeat(scroll + autoScroll * Time.deltaTime, tileWidth * 2f);
        float baseX = camX * parallax + scroll;
        int center = Mathf.RoundToInt((camX - baseX) / tileWidth);
        int half = tiles.Length / 2;

        for (int i = 0; i < tiles.Length; i++)
        {
            int m = center + i - half;
            tiles[i].transform.position = new Vector3(baseX + m * tileWidth, tileY, tileZ);
            bool odd = Mathf.Abs(m) % 2 != 0;
            tiles[i].flipX = odd ? !baseFlip : baseFlip;
        }
    }
}