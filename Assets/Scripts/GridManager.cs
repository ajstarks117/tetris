using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Board Settings")]
    public int columns = 12;
    public int rows = 20;
    public float cellSize = 1f;

    [Header("Sprite Assets")]
    [SerializeField] private Sprite customBlockSprite;
    [SerializeField] private Sprite gridCellSprite;
    [SerializeField] private Sprite bombSprite;

    [Header("Visual Settings")]
    public Color emptyCellColor = Color.white;
    public Color boardColor = new Color(0.06f, 0.10f, 0.16f);

    [Range(0.7f, 1f)]
    [SerializeField] private float blockFill = 0.96f;

    [Range(0.7f, 1f)]
    [SerializeField] private float cellFill = 1f;

    [Header("Board Position")]
    [SerializeField] private float boardOffsetY = -0.25f;

    public Transform[,] lockedCells { get; private set; }
    public Sprite BlockSprite { get; private set; }

    private Sprite fallbackSprite;
    private Texture2D fallbackTexture;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Only one GridManager is allowed.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        lockedCells = new Transform[columns, rows];

        CreateFallbackSprite();

        BlockSprite = customBlockSprite != null
            ? customBlockSprite
            : fallbackSprite;

        CreateBoard();
    }

    private void CreateFallbackSprite()
    {
        fallbackTexture = new Texture2D(1, 1);
        fallbackTexture.name = "RuntimeBlockTexture";
        fallbackTexture.SetPixel(0, 0, Color.white);
        fallbackTexture.Apply();

        fallbackSprite = Sprite.Create(
            fallbackTexture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );
    }

    // Scale imported sprites to a specified world-space size.
    private void FitSprite(
        Transform target,
        Sprite sprite,
        float width,
        float height
    )
    {
        if (sprite == null)
            return;

        Vector2 size = sprite.bounds.size;

        if (size.x <= 0f || size.y <= 0f)
            return;

        target.localScale = new Vector3(
            width / size.x,
            height / size.y,
            1f
        );
    }

    private void CreateBoard()
    {
        // Background uses the plain fallback sprite,
        // not the glossy block sprite.
        GameObject backdrop =
            new GameObject("Board Background");

        backdrop.transform.SetParent(transform, false);
        backdrop.transform.position =
            new Vector3(0f, boardOffsetY, 1f);

        SpriteRenderer bgRenderer =
            backdrop.AddComponent<SpriteRenderer>();

        bgRenderer.sprite = fallbackSprite;
        bgRenderer.color = boardColor;
        bgRenderer.sortingOrder = -2;

        FitSprite(
            backdrop.transform,
            fallbackSprite,
            columns * cellSize + 0.1f,
            rows * cellSize + 0.1f
        );

        // Create the 12 x 20 empty grid cells.
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                GameObject cell =
                    new GameObject($"Cell_{x}_{y}");

                cell.transform.SetParent(transform, false);
                cell.transform.position = GridToWorld(x, y);

                SpriteRenderer renderer =
                    cell.AddComponent<SpriteRenderer>();

                Sprite selectedSprite =
                    gridCellSprite != null
                    ? gridCellSprite
                    : fallbackSprite;

                renderer.sprite = selectedSprite;
                renderer.color = emptyCellColor;
                renderer.sortingOrder = -1;

                FitSprite(
                    cell.transform,
                    selectedSprite,
                    cellSize * cellFill,
                    cellSize * cellFill
                );
            }
        }
    }

    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(
            (x - (columns - 1) / 2f) * cellSize,
            (y - (rows - 1) / 2f) * cellSize + boardOffsetY,
            0f
        );
    }

    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < columns
            && y >= 0 && y < rows;
    }

    public bool IsCellOccupied(int x, int y)
    {
        if (!IsInsideGrid(x, y))
            return true;

        return lockedCells[x, y] != null;
    }

    // Creates a visible block for a tetromino.
    public GameObject CreateBlock(
        Transform parent,
        Vector2Int localCell,
        Color color
    )
    {
        GameObject block = new GameObject("Block");

        block.transform.SetParent(parent, false);

        block.transform.localPosition = new Vector3(
            localCell.x * cellSize,
            localCell.y * cellSize,
            0f
        );

        SpriteRenderer renderer =
            block.AddComponent<SpriteRenderer>();

        renderer.sprite = BlockSprite;
        renderer.color = color;
        renderer.sortingOrder = 0;

        FitSprite(
            block.transform,
            BlockSprite,
            cellSize * blockFill,
            cellSize * blockFill
        );

        return block;
    }

    // Visual-only change. Explosion rules remain in LockTetromino.
    public void ApplyBombVisual(Transform block)
    {
        if (block == null) return;

        SpriteRenderer renderer = block.GetComponent<SpriteRenderer>();
        if (renderer == null) return;

        if (bombSprite == null)
        {
            renderer.color = new Color(1f, 0.25f, 0.15f);
            Debug.LogWarning("Bomb Sprite is not assigned on GridManager.");
            return;
        }

        renderer.sprite = bombSprite;
        renderer.color = Color.white;
        FitSprite(block, bombSprite, cellSize * blockFill, cellSize * blockFill);
    }

    public void LockTetromino(
        Tetromino piece,
        Vector2Int gridPosition,
        bool isBomb,
        int bombCellIndex
    )
    {
        Transform[] blocks =
            new Transform[piece.Cells.Length];

        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i] = piece.transform.GetChild(i);
        }

        Vector2Int bombCenter = Vector2Int.zero;

        if (isBomb)
        {
            bombCenter =
                gridPosition + piece.Cells[bombCellIndex];
        }

        HashSet<Transform> bombPieceBlocks =
            new HashSet<Transform>(blocks);

        for (int i = 0; i < piece.Cells.Length; i++)
        {
            Vector2Int cell =
                gridPosition + piece.Cells[i];

            if (!IsInsideGrid(cell.x, cell.y))
            {
                Debug.LogError(
                    "Cannot lock outside grid: " + cell
                );
                continue;
            }

            Transform block = blocks[i];

            lockedCells[cell.x, cell.y] = block;

            block.SetParent(transform, true);
            block.position = GridToWorld(cell.x, cell.y);
        }

        Destroy(piece.gameObject);

        if (isBomb)
        {
            DetonateBomb(
                bombCenter,
                bombPieceBlocks
            );
        }

        ClearFullRows();
    }

    private void DetonateBomb(
        Vector2Int center,
        HashSet<Transform> bombPieceBlocks
    )
    {
        int destroyedLockedBlocks = 0;

        if (BombExplosionEffect.Instance != null)
        {
            BombExplosionEffect.Instance.Play(center);
        }

        // Destroy cells in a 3 x 3 area.
        for (int x = center.x - 1;
             x <= center.x + 1;
             x++)
        {
            for (int y = center.y - 1;
                 y <= center.y + 1;
                 y++)
            {
                if (!IsInsideGrid(x, y))
                    continue;

                Transform block = lockedCells[x, y];

                if (block == null)
                    continue;

                // No bonus points for the bomb
                // tetromino's own blocks.
                if (!bombPieceBlocks.Contains(block))
                {
                    destroyedLockedBlocks++;
                }

                Destroy(block.gameObject);
                lockedCells[x, y] = null;
            }
        }

        GameEvents.RaiseBombBlocksDestroyed(
            destroyedLockedBlocks
        );

        Debug.Log(
            $"Bomb detonated! Destroyed " +
            $"{destroyedLockedBlocks} existing blocks."
        );
    }

    private void ClearFullRows()
    {
        int clearedCount = 0;

        for (int y = 0; y < rows; y++)
        {
            bool full = true;

            for (int x = 0; x < columns; x++)
            {
                if (lockedCells[x, y] == null)
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                ClearRow(y);
                ShiftRowsDown(y);
                clearedCount++;

                // Recheck the same row after shifting.
                y--;
            }
        }

        if (clearedCount > 0)
        {
            GameEvents.RaiseLinesCleared(
                clearedCount
            );
        }
    }

    private void ClearRow(int y)
    {
        for (int x = 0; x < columns; x++)
        {
            Transform block = lockedCells[x, y];

            if (block != null)
            {
                Destroy(block.gameObject);
            }

            lockedCells[x, y] = null;
        }
    }

    private void ShiftRowsDown(int clearedY)
    {
        for (int y = clearedY + 1; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Transform block = lockedCells[x, y];

                lockedCells[x, y - 1] = block;
                lockedCells[x, y] = null;

                if (block != null)
                {
                    block.position =
                        GridToWorld(x, y - 1);
                }
            }
        }

        for (int x = 0; x < columns; x++)
        {
            lockedCells[x, rows - 1] = null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (fallbackSprite != null)
            Destroy(fallbackSprite);

        if (fallbackTexture != null)
            Destroy(fallbackTexture);
    }
}
