using UnityEngine;
using TMPro;

public class GravityStatusUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;

    private MovementController controller;

    private void Update()
    {
        if (statusText == null)
            return;

        // Do not overwrite the game-over status.
        if (statusText.text.Contains("GAME OVER"))
            return;

        // Find the currently active tetromino controller.
        if (controller == null)
        {
            controller =
                FindAnyObjectByType<MovementController>();
        }

        if (controller != null &&
            controller.IsGravityReversalActive)
        {
            statusText.text =
                "GRAVITY UP: " +
                controller.GravityTimeRemaining.ToString("F1") +
                "s";

            statusText.color =
                new Color(0.4f, 0.75f, 1f);
        }
        else
        {
            statusText.text = "STATUS PLAYING";
            statusText.color = Color.white;
        }
    }
}
