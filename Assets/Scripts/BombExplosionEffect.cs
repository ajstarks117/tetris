using System.Collections;
using UnityEngine;

public class BombExplosionEffect : MonoBehaviour
{
    public static BombExplosionEffect Instance { get; private set; }

    [SerializeField] private float flashDuration = 0.2f;
    [SerializeField] private Color flashColor =
        new Color(1f, 0.55f, 0.1f, 0.65f);

    private void Awake()
    {
        Instance = this;
    }

    public void Play(Vector2Int center)
    {
        StartCoroutine(Flash(center));
    }

    private IEnumerator Flash(Vector2Int center)
    {
        GridManager grid = GridManager.Instance;

        if (grid == null)
            yield break;

        GameObject flash = new GameObject("BombFlash");
        flash.transform.position =
            grid.GridToWorld(center.x, center.y);

        SpriteRenderer renderer =
            flash.AddComponent<SpriteRenderer>();

        renderer.sprite = grid.BlockSprite;
        renderer.color = flashColor;
        renderer.sortingOrder = 20;

        Vector2 spriteSize = renderer.sprite.bounds.size;
        float size = grid.cellSize * 3f;

        flash.transform.localScale = new Vector3(
            size / spriteSize.x,
            size / spriteSize.y,
            1f
        );

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            Color color = flashColor;
            color.a *= 1f - Mathf.Clamp01(
                elapsed / flashDuration
            );

            renderer.color = color;
            yield return null;
        }

        Destroy(flash);
    }
}
