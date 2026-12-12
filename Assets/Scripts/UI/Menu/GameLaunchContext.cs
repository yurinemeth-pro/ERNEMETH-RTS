public enum GameLaunchMode
{
    None,
    Story,
    Sandbox,
    Development
}

public static class GameLaunchContext
{
    public static GameLaunchMode Mode { get; set; } = GameLaunchMode.None;
}
