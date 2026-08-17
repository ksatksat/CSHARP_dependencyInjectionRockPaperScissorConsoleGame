namespace DepInjSimpGame//DISimpGame
{
    class GameManager
    {
        private IPlayer _player_1;
        private IPlayer _player_2;
        //constructor type dependency injection
        public GameManager(IPlayer player_1, IPlayer player_2)
        {
            _player_1 = player_1;
            _player_2 = player_2;
        }
        public RoundResult PlayRound()
        {
            Choice p1 = _player_1.GetChoice();
            Choice p2 = _player_2.GetChoice();
            Console.WriteLine($"Player 1 picks: {p1.ToString()}. " 
                + $"\nPlayer 2 picks: {p2.ToString()}.");
            if (p1 == p2)
            {
                return RoundResult.Draw;
            }
            // Special cases: Batman vs Thanos
            if (p1 == Choice.Batman && p2 == Choice.Thanos)
            {
                return RoundResult.Player_1_wins;
            }
            if (p2 == Choice.Batman && p1 == Choice.Thanos)
            {
                return RoundResult.Player_2_wins;
            }
            // General cases (assuming p1 > p2 means player 1 wins)
            if (p1 > p2)
            {
                return RoundResult.Player_1_wins;
            }
            else
            {
                return RoundResult.Player_2_wins;
            }
        }
    }
    public enum Choice
    {
        Batman,
        Spiderman,
        Antman,
        Wonderwoman,
        Blackwidow,
        Superman,
        Thanos
    }
    public enum RoundResult
    {
        Player_1_wins,
        Player_2_wins,
        Draw
    }
}