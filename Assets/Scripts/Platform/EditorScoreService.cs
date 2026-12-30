using UnityEngine;

public class EditorScoreService : IScoreService
{
    public void Send(int score)
    {
        Debug.Log($"[Platform] Editor: score {score} logged, not sent");
    }
}
