using UnityEngine;

public class ReverseGravityStrategy : IGravityStrategy
{
    public Vector2Int Direction => Vector2Int.up;
    public float FallInterval => 0.30f;

    // Hitting the ceiling must not lock the piece.
    public bool LockWhenBlocked => false;
}
