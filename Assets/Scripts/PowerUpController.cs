
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerUpController : MonoBehaviour
{
    [Header("Gravity Reversal")]
    public float gravityDuration = 4f;
    public float gravityCooldown = 35f;

    [Header("Bomb")]
    public float bombCooldown = 40f;

    [Header("Power-Up Buttons")]
    [SerializeField] private Button gravityButton;
    [SerializeField] private Button bombButton;

    private TMP_Text gravityButtonText;
    private TMP_Text bombButtonText;

    private TetrominoSpawner spawner;

    private float gravityReadyAt;
    private float bombReadyAt;

    private void OnEnable()
    {
        if (gravityButton != null)
            gravityButton.onClick.AddListener(ActivateGravity);

        if (bombButton != null)
            bombButton.onClick.AddListener(ActivateBomb);
    }

    private void OnDisable()
    {
        if (gravityButton != null)
            gravityButton.onClick.RemoveListener(ActivateGravity);

        if (bombButton != null)
            bombButton.onClick.RemoveListener(ActivateBomb);
    }

    private void Start()
    {
        spawner = FindObjectOfType<TetrominoSpawner>();

        if (gravityButton != null)
            gravityButtonText =
                gravityButton.GetComponentInChildren<TMP_Text>(true);

        if (bombButton != null)
            bombButtonText =
                bombButton.GetComponentInChildren<TMP_Text>(true);

        RefreshButtons();
    }

    private void Update()
    {
        RefreshButtons();
    }

    private MovementController GetActiveController()
    {
        if (spawner == null || spawner.CurrentTetromino == null)
            return null;

        return spawner.CurrentTetromino
            .GetComponent<MovementController>();
    }

    private void ActivateGravity()
    {
        MovementController controller = GetActiveController();

        if (controller == null)
            return;

        if (Time.time < gravityReadyAt ||
            controller.IsGravityReversalActive)
            return;

        if (controller.TryActivateGravityReversal(gravityDuration))
        {
            gravityReadyAt =
                Time.time + gravityDuration + gravityCooldown;
        }

        RefreshButtons();
    }

    private void ActivateBomb()
    {
        MovementController controller = GetActiveController();

        if (controller == null || spawner == null)
            return;

        if (Time.time < bombReadyAt)
            return;

        if (spawner.CurrentTetromino.IsBomb)
            return;

        if (controller.TryActivateBomb())
            bombReadyAt = Time.time + bombCooldown;

        RefreshButtons();
    }

    private void RefreshButtons()
    {
        MovementController controller = GetActiveController();

        bool gravityActive =
            controller != null &&
            controller.IsGravityReversalActive;

        bool gravityReady = Time.time >= gravityReadyAt;

        bool bombAlreadyArmed =
            spawner != null &&
            spawner.CurrentTetromino != null &&
            spawner.CurrentTetromino.IsBomb;

        bool bombReady = Time.time >= bombReadyAt;

        // Gravity button
        if (gravityButton != null)
        {
            gravityButton.interactable =
                controller != null &&
                gravityReady &&
                !gravityActive;

            if (gravityButtonText != null)
            {
                if (gravityActive)
                {
                    gravityButtonText.text = "GRAVITY ACTIVE";
                }
                else if (!gravityReady)
                {
                    int remaining = Mathf.CeilToInt(
                        gravityReadyAt - Time.time
                    );

                    gravityButtonText.text =
                        $"GRAVITY ({remaining}s)";
                }
                else
                {
                    gravityButtonText.text = "GRAVITY REVERSAL";
                }
            }
        }

        // Bomb button
        if (bombButton != null)
        {
            bombButton.interactable =
                controller != null &&
                bombReady &&
                !bombAlreadyArmed;

            if (bombButtonText != null)
            {
                if (bombAlreadyArmed)
                {
                    bombButtonText.text = "BOMB ARMED";
                }
                else if (!bombReady)
                {
                    int remaining = Mathf.CeilToInt(
                        bombReadyAt - Time.time
                    );

                    bombButtonText.text = $"BOMB ({remaining}s)";
                }
                else
                {
                    bombButtonText.text = "BOMB";
                }
            }
        }
    }
}
