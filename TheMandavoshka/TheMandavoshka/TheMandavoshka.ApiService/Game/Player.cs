namespace TheMandavoshka.ApiService.Game;

public sealed class Player
{
    public PlayerColor Color { get; }
    public int Kills { get; internal set; }
    public int Deaths { get; internal set; }
    public IReadOnlyList<Piece> Pieces { get; }

    public Player(PlayerColor color)
    {
        if (!Enum.IsDefined(color))
            throw new ArgumentOutOfRangeException(nameof(color));

        Color = color;
        Pieces = Array.AsReadOnly(Enumerable.Range(1, 4)
            .Select(number => new Piece(number, color)).ToArray());
    }
}
