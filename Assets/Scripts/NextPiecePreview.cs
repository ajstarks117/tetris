using UnityEngine;
using UnityEngine.UI;

public class NextPiecePreview : MonoBehaviour
{
    [Header("Preview Settings")]
    [SerializeField] private RectTransform previewArea;
    [SerializeField] private float blockSize = 24f;
    [SerializeField] private float spacing = 3f;

    private readonly System.Collections.Generic.List<GameObject>
        previewBlocks = new System.Collections.Generic.List<GameObject>();

    public void ShowNextPiece(Tetromino.Shape shape)
    {
        if (previewArea == null)
        {
            Debug.LogWarning("PreviewArea is not assigned.");
            return;
        }

        ClearPreview();

        Vector2Int[] cells = GetShapeCells(shape);
        Color color = GetShapeColor(shape);

        int minX = int.MaxValue;
        int maxX = int.MinValue;
        int minY = int.MaxValue;
        int maxY = int.MinValue;

        foreach (Vector2Int cell in cells)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);
            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        float step = blockSize + spacing;
        float centerX = (minX + maxX) * 0.5f;
        float centerY = (minY + maxY) * 0.5f;

        foreach (Vector2Int cell in cells)
        {
            GameObject block = new GameObject(
                "PreviewBlock",
                typeof(RectTransform),
                typeof(Image)
            );

            block.transform.SetParent(previewArea, false);

            RectTransform rect =
                block.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(blockSize, blockSize);

            rect.anchoredPosition = new Vector2(
                (cell.x - centerX) * step,
                (cell.y - centerY) * step
            );

            Image image = block.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;

            previewBlocks.Add(block);
        }
    }

    private void ClearPreview()
    {
        foreach (GameObject block in previewBlocks)
        {
            if (block != null)
            {
                block.SetActive(false);
                Destroy(block);
            }
        }

        previewBlocks.Clear();
    }

    private Vector2Int[] GetShapeCells(Tetromino.Shape shape)
    {
        switch (shape)
        {
            case Tetromino.Shape.I:
                return new[]
                {
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1),
                    new Vector2Int(3, 1)
                };

            case Tetromino.Shape.O:
                return new[]
                {
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1),
                    new Vector2Int(1, 2),
                    new Vector2Int(2, 2)
                };

            case Tetromino.Shape.T:
                return new[]
                {
                    new Vector2Int(1, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };

            case Tetromino.Shape.S:
                return new[]
                {
                    new Vector2Int(1, 2),
                    new Vector2Int(2, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                };

            case Tetromino.Shape.Z:
                return new[]
                {
                    new Vector2Int(0, 2),
                    new Vector2Int(1, 2),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };

            case Tetromino.Shape.J:
                return new[]
                {
                    new Vector2Int(0, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };

            default:
                return new[]
                {
                    new Vector2Int(2, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1)
                };
        }
    }

    private Color GetShapeColor(Tetromino.Shape shape)
    {
        switch (shape)
        {
            case Tetromino.Shape.I:
                return new Color(0.20f, 0.72f, 0.80f);
            case Tetromino.Shape.O:
                return new Color(0.94f, 0.75f, 0.28f);
            case Tetromino.Shape.T:
                return new Color(0.60f, 0.43f, 0.78f);
            case Tetromino.Shape.S:
                return new Color(0.34f, 0.70f, 0.48f);
            case Tetromino.Shape.Z:
                return new Color(0.86f, 0.35f, 0.39f);
            case Tetromino.Shape.J:
                return new Color(0.30f, 0.48f, 0.85f);
            default:
                return new Color(0.92f, 0.57f, 0.30f);
        }
    }
}
