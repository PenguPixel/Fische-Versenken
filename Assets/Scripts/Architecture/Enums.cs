public enum GameState
{
    MainMenu,
    WaitingForPlayers,
    Placing,
    MyTurn,
    OpponentTurn,
    Paused,
    GameOver
}

public enum ShotResult
{
    Water,
    Hit,
    Sunk
}

public enum TargetGrid
{
    PlayerGrid,
    OpponentGrid
}