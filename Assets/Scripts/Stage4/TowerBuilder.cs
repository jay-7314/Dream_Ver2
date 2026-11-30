using UnityEngine;
using UnityEngine.Tilemaps;

public class TowerBuilder : MonoBehaviour
{
    [SerializeField] Tilemap tilemap;
    [SerializeField] TileBase tile;
    [SerializeField] Vector2Int origin = Vector2Int.zero;
    [SerializeField] int floors = 5;
    [SerializeField] int innerWidth = 28;
    [SerializeField] int innerHeight = 8;
    [SerializeField] int wall = 2;
    [SerializeField] int thickness = 2;
    [SerializeField] int shaftWidth = 4;
    [SerializeField] bool clearFirst = true;

    [ContextMenu("Build Tower")]
    void Build()
    {
        if (tilemap == null || tile == null)
        {
            Debug.LogWarning("Tilemap과 Tile을 먼저 연결하세요");
            return;
        }

        if (clearFirst) tilemap.ClearAllTiles();

        int pitch = innerHeight + thickness;
        int totalW = innerWidth + wall * 2;
        int totalH = floors * pitch + thickness;

        // 1) 전체를 꽉 채운다
        for (int x = 0; x < totalW; x++)
            for (int y = 0; y < totalH; y++)
                tilemap.SetTile(new Vector3Int(origin.x + x, origin.y + y, 0), tile);

        // 2) 층마다 방을 파낸다
        for (int f = 0; f < floors; f++)
        {
            int roomY = thickness + f * pitch;

            for (int x = wall; x < wall + innerWidth; x++)
                for (int y = roomY; y < roomY + innerHeight; y++)
                    Carve(x, y);

            // 3) 마지막 층을 뺀 나머지는 천장 오른쪽에 구멍을 뚫는다
            if (f < floors - 1)
            {
                for (int x = wall + innerWidth - shaftWidth; x < wall + innerWidth; x++)
                    for (int y = roomY + innerHeight; y < roomY + pitch; y++)
                        Carve(x, y);
            }
        }

        Debug.Log("탑 만들기 완료 : " + totalW + " x " + totalH);
    }

    [ContextMenu("Clear Tower")]
    void ClearTower()
    {
        if (tilemap != null) tilemap.ClearAllTiles();
    }

    void Carve(int x, int y)
    {
        tilemap.SetTile(new Vector3Int(origin.x + x, origin.y + y, 0), null);
    }
}