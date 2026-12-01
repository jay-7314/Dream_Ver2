using UnityEngine;
using UnityEngine.Tilemaps;

public class TowerBuilder : MonoBehaviour
{
    [SerializeField] Tilemap tilemap;
    [SerializeField] TileBase[] slabTiles;
    [SerializeField] TileBase[] wallTiles;
    [SerializeField] TileBase ceilingTile;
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
        if (tilemap == null || slabTiles == null || slabTiles.Length == 0)
        {
            Debug.LogWarning("Tilemap과 Slab Tiles를 먼저 연결하세요");
            return;
        }

        if (clearFirst) tilemap.ClearAllTiles();

        int pitch = innerHeight + thickness;
        int totalW = innerWidth + wall * 2;
        int totalH = floors * pitch + thickness;

        for (int x = 0; x < totalW; x++)
        {
            for (int y = 0; y < totalH; y++)
            {
                int band = y / pitch;
                int rem = y % pitch;
                bool sideWall = x < wall || x >= wall + innerWidth;
                bool inSlab = rem < thickness;

                // 방 안쪽은 비워 둔다
                if (!inSlab && !sideWall) continue;

                // 층 사이 천장 오른쪽 구멍
                if (inSlab && !sideWall && band > 0 && band < floors
                    && x >= wall + innerWidth - shaftWidth) continue;

                TileBase t;
                if (band >= floors) t = ceilingTile != null ? ceilingTile : Pick(slabTiles, floors - 1);
                else if (sideWall) t = Pick(wallTiles, band);
                else t = Pick(slabTiles, band);

                tilemap.SetTile(new Vector3Int(origin.x + x, origin.y + y, 0), t);
            }
        }

        Debug.Log("탑 만들기 완료 : " + totalW + " x " + totalH);
    }

    [ContextMenu("Clear Tower")]
    void ClearTower()
    {
        if (tilemap != null) tilemap.ClearAllTiles();
    }

    TileBase Pick(TileBase[] list, int index)
    {
        if (list == null || list.Length == 0) return Pick(slabTiles, index);
        return list[Mathf.Min(index, list.Length - 1)];
    }
}