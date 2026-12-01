namespace TheMandavoshka.ApiService.Game;
public sealed record Move(int Number, Position Destination, int Steps)
{
 public Position Landing { get; init; } = Destination;
}
public sealed class GameSession
{
 public Board Board {get;} = new();
 public Player[] Players {get;} = Enum.GetValues<PlayerColor>().Select(c=>new Player(c)).ToArray();
 int index, used;
 public Player Current => Players[index];
 public Player? Winner {get;private set;}
 public DiceRoll? Roll {get;private set;}
 public bool Awaiting {get;private set;} = true;
 public string Message {get;private set;} = "Бросьте кубики.";
 public int Die => used==0 ? Roll!.Higher : Roll!.Lower;
 public static Position Route(PlayerColor c,int s) {
  if(s>40) {int d=s-40;return c switch {PlayerColor.Blue=>new(5,d),PlayerColor.Yellow=>new(10-d,5),PlayerColor.Red=>new(5,10-d),_=>new(d,5)};}
  int i=((5+(int)c*10-s)%40+40)%40;
  return i<10?new(i,0):i<20?new(10,i-10):i<30?new(30-i,10):new(0,40-i);
 }
 public Move[] Moves() => Awaiting || Winner!=null ? [] : Current.Pieces
  .Where(p=>p.State!=PieceState.Reserve || (Die==6 && p.Number==Current.Pieces.Where(f=>f.State==PieceState.Reserve).Min(f=>f.Number)))
  .Where(HasClearPath)
  .Select(p=>new Move(p.Number,default,p.State==PieceState.Reserve?0:p.StepsTravelled+Die))
  .Where(m=>m.Steps<=44).Select(m=>m with {Destination=Route(Current.Color,m.Steps)})
  .Select(m=>m with {Landing=m.Destination})
  .Select(ApplyArrow)
  .Where(m=>!Current.Pieces.Any(p=>p.Number!=m.Number && (p.Position==m.Destination || p.Position==m.Landing))).ToArray();
 private bool HasClearPath(Piece piece) {
  if(piece.State==PieceState.Reserve)return true;
  if(piece.StepsTravelled+Die>44)return false;
  // The final cell may contain an enemy; every intermediate cell must be empty.
  for(var offset=1;offset<Die;offset++) {
   var position=Route(piece.Owner,piece.StepsTravelled+offset);
   if(Players.SelectMany(p=>p.Pieces).Any(other=>other!=piece && other.Position==position))return false;
  }
  return true;
 }
 private Move ApplyArrow(Move move) {
  var arrow=Board.Arrows.FirstOrDefault(a=>a.From==move.Destination);
  if(arrow is null)return move;
  // Signed distance: short arrows move backwards, long arrows shortcut forwards.
  var delta=Enumerable.Range(-19,40).Single(d=>Route(Current.Color, ((move.Steps+d)%40+40)%40)==arrow.To);
  var steps=move.Steps+delta;
  if(steps>40)steps-=40;
  return move with {Destination=arrow.To,Steps=steps};
 }
 public void Throw() => Throw(new DiceRoll(Random.Shared.Next(1,7),Random.Shared.Next(1,7)));
 public void Throw(DiceRoll roll) {
  if(!Awaiting || Winner!=null) throw new InvalidOperationException();
  Roll=roll;used=0;Awaiting=false;Message=$"Выпало {roll.Higher} и {roll.Lower}. Выберите подсвеченную клетку.";Advance();
 }
 public void Play(Move m) {
  if(!Moves().Contains(m))throw new InvalidOperationException();
  Message="Ход выполнен.";
  foreach(var enemy in Players.Where(p=>p!=Current).SelectMany(p=>p.Pieces).Where(p=>p.Position==m.Destination || p.Position==m.Landing)) {
   Current.Kills++;
   Players.Single(p=>p.Color==enemy.Owner).Deaths++;
   enemy.Position=null;enemy.StepsTravelled=0;enemy.State=PieceState.Reserve;Message="Чужая фишка срублена и возвращена в резерв.";
  }
  var piece=Current.Pieces.Single(p=>p.Number==m.Number);
  piece.Position=m.Destination;piece.StepsTravelled=m.Steps;piece.State=m.Steps>40?PieceState.AtHome:PieceState.OnPerimeter;used++;
  if(Current.Pieces.All(p=>p.StepsTravelled>40)){Winner=Current;return;} Advance();
 }
 void Advance() {
  while(used<2 && Moves().Length==0){Message+=$" Нет ходов на {Die}.";used++;}
  if(used==2){index=(index+1)%4;Awaiting=true;Message+=" Очередь следующего игрока.";}
 }
}
