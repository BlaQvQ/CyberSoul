using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class TilemapSkin
{
    public Tilemap tilemap;

    [Tooltip("Pierwszy kafelek jest podstawowy, kolejne pojawiają się rzadko jako warianty.")]
    public TileBase[] tiles;
}

[System.Serializable]
public class WallFrontSource
{
    public Tilemap wallTilemap;
    public TileBase[] frontTiles;
}

public class LevelTileSkinner : MonoBehaviour
{
    [Header("Podmiana grafiki na istniejących Tilemapach")]
    public TilemapSkin[] skins;

    [Header("Przednie ściany")]
    public Tilemap wallFrontTilemap;
    public WallFrontSource[] wallSources;

    [ContextMenu("Podmień grafiki kafelków")]
    private void ApplySkins()
    {
        foreach (TilemapSkin skin in skins)
        {
            RecordUndo(skin.tilemap, "Podmień grafiki kafelków");

            foreach (Vector3Int cell in skin.tilemap.cellBounds.allPositionsWithin)
            {
                if (skin.tilemap.HasTile(cell))
                {
                    skin.tilemap.SetTile(cell, PickVariant(skin.tiles, cell));
                }
            }

            // Kolor Tilemapy barwi każdy kafelek, więc po podmianie musi być biały.
            skin.tilemap.color = Color.white;
        }
    }

    [ContextMenu("Generuj przednie ściany")]
    private void GenerateWallFronts()
    {
        RecordUndo(wallFrontTilemap, "Generuj przednie ściany");
        wallFrontTilemap.ClearAllTiles();

        foreach (WallFrontSource source in wallSources)
        {
            foreach (Vector3Int cell in source.wallTilemap.cellBounds.allPositionsWithin)
            {
                // W rzucie 3/4 widać przód tylko tych ścian, pod którymi nie ma
                // kolejnej ściany, także z drugiego materiału (mięso nad metalem).
                if (source.wallTilemap.HasTile(cell) && !IsAnyWall(cell + Vector3Int.down))
                {
                    wallFrontTilemap.SetTile(cell, PickVariant(source.frontTiles, cell));
                }
            }
        }
    }

    private bool IsAnyWall(Vector3Int cell)
    {
        foreach (WallFrontSource source in wallSources)
        {
            if (source.wallTilemap.HasTile(cell))
            {
                return true;
            }
        }
        return false;
    }

    // Wariant zależy od pozycji pola, a nie od Random, żeby ponowne
    // uruchomienie dawało ten sam układ i nie zaśmiecało zmian w Gicie.
    private static TileBase PickVariant(TileBase[] tiles, Vector3Int cell)
    {
        int hash = (cell.x * 73856093 ^ cell.y * 19349663) & 0x7fffffff;
        if (tiles.Length > 1 && hash % 8 == 0)
        {
            return tiles[1 + (hash / 8) % (tiles.Length - 1)];
        }
        return tiles[0];
    }

    private static void RecordUndo(Tilemap tilemap, string actionName)
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RegisterCompleteObjectUndo(tilemap, actionName);
#endif
    }
}