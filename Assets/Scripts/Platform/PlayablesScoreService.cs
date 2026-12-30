using UnityEngine;
using YTGameSDK;

public class PlayablesScoreService : IScoreService
{
    readonly YTGameWrapper wrapper;

    public PlayablesScoreService(YTGameWrapper wrapper)
    {
        this.wrapper = wrapper;
    }

    public void Send(int score)
    {
        Debug.Log($"[Platform] sendScore {score}");
        wrapper.SendGameScore(score);
    }
}
