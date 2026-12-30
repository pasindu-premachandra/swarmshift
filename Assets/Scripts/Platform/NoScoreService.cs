// For builds with nowhere to send a score: Meta and the web build.
public class NoScoreService : IScoreService
{
    public void Send(int score)
    {
    }
}
