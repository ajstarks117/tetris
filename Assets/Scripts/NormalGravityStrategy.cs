using UnityEngine;

public class NormalGravityStrategy : IGravityStrategy
{
    public Vector2Int Direction => Vector2Int.down;
    public float FallInterval => 0.8f;
    public bool LockWhenBlocked => true;
}
