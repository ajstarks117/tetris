using UnityEngine;

public class TetrominoSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public int spawnX = 4;
    public int spawnY = 16;

    [Header("Next Piece Preview")]
    [SerializeField] private NextPiecePreview nextPiecePreview;

    public Tetromino CurrentTetromino { get; private set; }

    private Tetromino.Shape nextShape;
    private bool gameOver;

    private void Start()
    {
        nextShape = GetRandomShape();
        SpawnTetromino();
    }

    private Tetromino.Shape GetRandomShape()
    {
        return (Tetromino.Shape)Random.Range(0, 7);
    }

    public void SpawnTetromino()
    {
        if (gameOver)
            return;

        GridManager grid = GridManager.Instance;

        if (grid == null)
        {
            Debug.LogError("GridManager is missing.");
            return;
        }

        // Use the previously generated next piece.
        Tetromino.Shape currentShape = nextShape;

        // Generate the following piece.
        nextShape = GetRandomShape();

        GameObject pieceObject = new GameObject(
            "ActiveTetromino_" + currentShape
        );

        pieceObject.transform.position =
            grid.GridToWorld(spawnX, spawnY);

        Tetromino piece =
            pieceObject.AddComponent<Tetromino>();

        piece.Initialize(currentShape);

        MovementController controller =
            pieceObject.AddComponent<MovementController>();

        controller.Initialize(
            piece,
            this,
            new Vector2Int(spawnX, spawnY)
        );

        CurrentTetromino = piece;

        // Refresh the next-piece display.
        if (nextPiecePreview != null)
            nextPiecePreview.ShowNextPiece(nextShape);

        Debug.Log("Spawned tetromino: " + currentShape);
    }

    public void SetGameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        GameEvents.RaiseGameOver();

        Debug.Log("GAME OVER");
    }
}
