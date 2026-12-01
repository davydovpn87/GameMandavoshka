namespace TheMandavoshka.ApiService.Game;

public enum PieceState
{
    Reserve,
    OnPerimeter,
    AtHome,
    Finished
}

public sealed class Piece
{
    public int Number { get; }
    public PlayerColor Owner { get; }
    public PieceState State { get; internal set; } = PieceState.Reserve;
    public Position? Position { get; internal set; }
    public int StepsTravelled { get; internal set; }

    internal Piece(int number, PlayerColor owner)
    {
        Number = number;
        Owner = owner;
    }
}
