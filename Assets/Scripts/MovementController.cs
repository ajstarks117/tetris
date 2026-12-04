using UnityEngine;

public class MovementController : MonoBehaviour
{
    private Tetromino piece;
    private TetrominoSpawner spawner;
    private GridManager grid;

    private Vector2Int gridPosition;
    private float fallTimer;
    private bool locked;

    private IGravityStrategy gravityStrategy;

    public void Initialize(
        Tetromino tetromino,
        TetrominoSpawner owner,
        Vector2Int spawnPosition
    )
    {
        piece = tetromino;
        spawner = owner;
        grid = GridManager.Instance;
        gridPosition = spawnPosition;

        gravityStrategy = new NormalGravityStrategy();

        UpdateWorldPosition();

        
        if (!CanPlace(gridPosition, piece.Cells))
        {
            spawner.SetGameOver();
            Destroy(piece.gameObject);
            locked = true;
            return;
        }
    }

    private void Update()
    {
        if (locked || piece == null)
            return;

        HandleInput();

        fallTimer += Time.deltaTime;

        
        if (fallTimer >= gravityStrategy.FallInterval)
        {
            fallTimer = 0f;

            if (!TryMove(gravityStrategy.Direction))
            {
                if (gravityStrategy.LockWhenBlocked)
                    LockPiece();
            }
        }
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A))
        {
            TryMove(Vector2Int.left);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) ||
            Input.GetKeyDown(KeyCode.D))
        {
            TryMove(Vector2Int.right);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.S))
        {
            if (!TryMove(Vector2Int.down))
                LockPiece();
            else
                fallTimer = 0f;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.X))
        {
            TryRotate(true);
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            TryRotate(false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            HardDrop();
        }
    }

    private bool TryMove(Vector2Int direction)
    {
        Vector2Int target = gridPosition + direction;

        if (!CanPlace(target, piece.Cells))
            return false;

        gridPosition = target;
        UpdateWorldPosition();

        return true;
    }

    private void TryRotate(bool clockwise)
    {
        if (clockwise)
            piece.RotateClockwise();
        else
            piece.RotateCounterClockwise();

        if (!CanPlace(gridPosition, piece.Cells))
        {
            // Restore the previous orientation.
            if (clockwise)
                piece.RotateCounterClockwise();
            else
                piece.RotateClockwise();
        }
        else
        {
            UpdateWorldPosition();
        }
    }

    private bool CanPlace(
        Vector2Int origin,
        Vector2Int[] cells
    )
    {
        foreach (Vector2Int localCell in cells)
        {
            Vector2Int target = origin + localCell;

            if (!grid.IsInsideGrid(target.x, target.y))
                return false;

            if (grid.IsCellOccupied(target.x, target.y))
                return false;
        }

        return true;
    }

    private void UpdateWorldPosition()
    {
        transform.position =
            grid.GridToWorld(gridPosition.x, gridPosition.y);
    }

    
    private void LockPiece()
    {
        if (locked)
            return;

        locked = true;

        grid.LockTetromino(
            piece,
            gridPosition,
            piece.IsBomb,
            piece.BombCellIndex
        );

        spawner.SpawnTetromino();
    }

    private void HardDrop()
    {
        while (TryMove(Vector2Int.down))
        {
            // Continue until the piece reaches an obstacle.
        }

        LockPiece();
    }

    
    public bool IsGravityReversalActive { get; private set; }
    public float GravityTimeRemaining { get; private set; }

    public bool TryActivateGravityReversal(float duration)
    {
        if (locked || piece == null || IsGravityReversalActive)
            return false;

        StartCoroutine(GravityReversalRoutine(duration));
        return true;
    }

    
    private System.Collections.IEnumerator GravityReversalRoutine(
        float duration)
    {
        IsGravityReversalActive = true;
        GravityTimeRemaining = duration;

        gravityStrategy = new ReverseGravityStrategy();
        fallTimer = 0f;

        while (GravityTimeRemaining > 0f)
        {
            GravityTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        GravityTimeRemaining = 0f;
        gravityStrategy = new NormalGravityStrategy();
        fallTimer = 0f;
        IsGravityReversalActive = false;
    }


    public bool TryActivateBomb()
    {
        if (locked || piece == null || piece.IsBomb)
            return false;

        piece.EnableBombMode();
        return true;
    }

}
