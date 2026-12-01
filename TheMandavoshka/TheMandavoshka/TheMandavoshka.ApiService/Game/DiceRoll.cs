namespace TheMandavoshka.ApiService.Game;

/// <summary>Two dice, resolved separately in descending order.</summary>
public sealed record DiceRoll
{
    public int Higher { get; }
    public int Lower { get; }

    public DiceRoll(int first, int second)
    {
        if (first is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(first));
        if (second is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(second));

        Higher = Math.Max(first, second);
        Lower = Math.Min(first, second);
    }
}
