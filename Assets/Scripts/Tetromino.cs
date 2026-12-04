
using UnityEngine;

public class Tetromino : MonoBehaviour
{
    public enum Shape { I, O, T, S, Z, J, L }

    public Shape shape { get; private set; }
    public Vector2Int[] Cells { get; private set; }
    public Color BlockColor { get; private set; }

    public bool IsBomb { get; private set; }
    public int BombCellIndex { get; private set; }

    private Transform[] blockTransforms;

    public void Initialize(Shape selectedShape)
    {
        shape = selectedShape;

        switch (shape)
        {
            case Shape.I:
                Cells = new[]
                {
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1),
                    new Vector2Int(3, 1)
                };
                BlockColor = new Color(0.20f, 0.72f, 0.80f);
                break;

            case Shape.O:
                Cells = new[]
                {
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1),
                    new Vector2Int(1, 2),
                    new Vector2Int(2, 2)
                };
                BlockColor = new Color(0.94f, 0.75f, 0.28f);
                break;

            case Shape.T:
                Cells = new[]
                {
                    new Vector2Int(1, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };
                BlockColor = new Color(0.60f, 0.43f, 0.78f);
                break;

            case Shape.S:
                Cells = new[]
                {
                    new Vector2Int(1, 2),
                    new Vector2Int(2, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                };
                BlockColor = new Color(0.34f, 0.70f, 0.48f);
                break;

            case Shape.Z:
                Cells = new[]
                {
                    new Vector2Int(0, 2),
                    new Vector2Int(1, 2),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };
                BlockColor = new Color(0.86f, 0.35f, 0.39f);
                break;

            case Shape.J:
                Cells = new[]
                {
                    new Vector2Int(0, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };
                BlockColor = new Color(0.30f, 0.48f, 0.85f);
                break;

            default: // L
                Cells = new[]
                {
                    new Vector2Int(2, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };
                BlockColor = new Color(0.92f, 0.57f, 0.30f);
                break;
        }

        CreateVisualBlocks();
    }

    private void CreateVisualBlocks()
    {
        blockTransforms = new Transform[Cells.Length];

        for (int i = 0; i < Cells.Length; i++)
        {
            GameObject block = GridManager.Instance.CreateBlock(
                transform,
                Cells[i],
                BlockColor
            );

            blockTransforms[i] = block.transform;
        }
    }

    public void RotateClockwise()
    {
        if (shape == Shape.O)
            return;

        Vector2Int[] rotated = new Vector2Int[Cells.Length];

        for (int i = 0; i < Cells.Length; i++)
        {
            Vector2Int cell = Cells[i];

            // Rotate around the local origin.
            rotated[i] = new Vector2Int(cell.y, -cell.x);
        }

        Cells = rotated;
        UpdateVisualPositions();
    }

    public void RotateCounterClockwise()
    {
        if (shape == Shape.O)
            return;

        Vector2Int[] rotated = new Vector2Int[Cells.Length];

        for (int i = 0; i < Cells.Length; i++)
        {
            Vector2Int cell = Cells[i];

            rotated[i] = new Vector2Int(-cell.y, cell.x);
        }

        Cells = rotated;
        UpdateVisualPositions();
    }

    private void UpdateVisualPositions()
    {
        for (int i = 0; i < Cells.Length; i++)
        {
            blockTransforms[i].localPosition = new Vector3(
                Cells[i].x * GridManager.Instance.cellSize,
                Cells[i].y * GridManager.Instance.cellSize,
                0f
            );
        }
    }

    public void EnableBombMode()
    {
        if (IsBomb)
            return;

        IsBomb = true;

        // Use the first cell in the shape as the bomb's center.
        BombCellIndex = 0;

        // Delegate sprite selection and sizing to the grid renderer.
        GridManager.Instance.ApplyBombVisual(
            blockTransforms[BombCellIndex]
        );
    }

}
