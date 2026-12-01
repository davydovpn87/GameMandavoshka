namespace TheMandavoshka.ApiService.Game;

/// <summary>Клетка поля; HomeOwner задаёт владельца домашней дорожки.</summary>
public sealed record Cell(Position Position, PlayerColor? HomeOwner = null);
