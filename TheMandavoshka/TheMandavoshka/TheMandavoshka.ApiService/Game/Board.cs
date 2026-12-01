namespace TheMandavoshka.ApiService.Game;

/// <summary>Поле 11 × 11: периметр и четыре домашние дорожки по четыре клетки.</summary>
public sealed class Board
{
    public const int Size = 11;
    public IReadOnlyList<BoardArrow> Arrows { get; } = Array.AsReadOnly(new BoardArrow[]
    {
        new(new(0, 3), new(3, 0)), new(new(7, 0), new(10, 3)),
        new(new(10, 7), new(7, 10)), new(new(3, 10), new(0, 7)),
        new(new(2, 0), new(2, 10)), new(new(10, 2), new(0, 2)),
        new(new(8, 10), new(8, 0)), new(new(0, 8), new(10, 8))
    });

    private readonly Dictionary<Position, Cell> cellsByPosition;

    public IReadOnlyList<Cell> Cells { get; }

    public Board()
    {
        var cells = new List<Cell>();

        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                var position = new Position(x, y);
                if (IsPerimeter(position))
                    cells.Add(new Cell(position));
            }
        }

        for (var depth = 1; depth <= 4; depth++)
        {
            cells.Add(new Cell(new Position(5, depth), PlayerColor.Blue));
            cells.Add(new Cell(new Position(10 - depth, 5), PlayerColor.Yellow));
            cells.Add(new Cell(new Position(5, 10 - depth), PlayerColor.Red));
            cells.Add(new Cell(new Position(depth, 5), PlayerColor.Green));
        }

        Cells = cells.AsReadOnly();
        cellsByPosition = cells.ToDictionary(cell => cell.Position);
    }

    public bool IsPlayable(Position position) => cellsByPosition.ContainsKey(position);

    private static bool IsPerimeter(Position position) =>
        position.X >= 0 && position.X < Size &&
        position.Y >= 0 && position.Y < Size &&
        (position.X == 0 || position.X == Size - 1 ||
         position.Y == 0 || position.Y == Size - 1);

    public Cell GetCell(Position position) =>
        cellsByPosition.TryGetValue(position, out var cell)
            ? cell
            : throw new ArgumentOutOfRangeException(nameof(position), position,
                "Клетка должна находиться на периметре или домашней дорожке поля 11 × 11.");
}
