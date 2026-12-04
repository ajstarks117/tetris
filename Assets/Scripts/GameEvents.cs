using System;

public static class GameEvents
{
    public static event Action<int> LinesCleared;
    public static event Action<int> BombBlocksDestroyed;
    public static event Action GameOver;

    public static void RaiseLinesCleared(int count)
    {
        LinesCleared?.Invoke(count);
    }

    public static void RaiseBombBlocksDestroyed(int count)
    {
        BombBlocksDestroyed?.Invoke(count);
    }

    public static void RaiseGameOver()
    {
        GameOver?.Invoke();
    }

    public static void ClearSubscribers()
    {
        LinesCleared = null;
        BombBlocksDestroyed = null;
        GameOver = null;
    }
}
