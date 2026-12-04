using UnityEngine;

public interface IGravityStrategy
{
    Vector2Int Direction { get; }
    float FallInterval { get; }

    bool LockWhenBlocked { get; }
}
