namespace TheMandavoshka.ApiService.Game;

public enum PlayerControl { Human, Killer, Peaceful, Normal, GoalSeeker }

public static class BotStrategy
{
    public static bool Captures(GameSession game, Move move) => game.Players
        .Where(p => p != game.Current).SelectMany(p => p.Pieces)
        .Any(p => p.Position == move.Landing || p.Position == move.Destination);

    public static Move Choose(GameSession game, PlayerControl control, Random? random = null)
    {
        if (control == PlayerControl.Human) throw new ArgumentException("Игрок управляется человеком.", nameof(control));
        random ??= Random.Shared;
        var moves = game.Moves();
        // Releasing a reserve piece takes priority over every personality.
        var entry = moves.FirstOrDefault(m => game.Current.Pieces
            .Single(p => p.Number == m.Number).State == PieceState.Reserve);
        if (entry is not null) return entry;
        if (moves.Length == 0) throw new InvalidOperationException("Нет доступных ходов.");
        if (control == PlayerControl.GoalSeeker)
        {
            // Prefer a move that gets a piece closest to its home, including arrow exits.
            var best = moves.Max(m => m.Steps);
            moves = moves.Where(m => m.Steps == best).ToArray();
        }
        else
        {
            var attacks = moves.Where(m => Captures(game, m)).ToArray();
            var peaceful = moves.Where(m => !Captures(game, m)).ToArray();
            moves = control switch
            {
                PlayerControl.Killer when attacks.Length > 0 => attacks,
                PlayerControl.Peaceful when peaceful.Length > 0 => peaceful,
                PlayerControl.Normal when attacks.Length > 0 && peaceful.Length > 0
                    => random.Next(2) == 0 ? attacks : peaceful,
                _ => moves
            };
        }
        return moves[random.Next(moves.Length)];
    }
}
