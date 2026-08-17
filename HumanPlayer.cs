namespace DepInjSimpGame//DISimpGame
{
    class HumanPlayer : IPlayer
    {
        public Choice GetChoice()
        {
            Choice playerChoice;
            do
            {
                Console.WriteLine("Select your fighter from list : "
                    +"\n(ba)Batman\n(sp)Spiderman\n(an)Antman"
                    +"\n(wo)Wonderwoman\n(bl)Blackwidow\n(su)Superman\n(th)Thanos");
                string input = Console.ReadLine().ToUpper();
                if (input == "BA")
                {
                    playerChoice = Choice.Batman;
                    break;
                }
                if (input == "SP")
                {
                    playerChoice = Choice.Spiderman;
                    break;
                }
                if (input == "AN")
                {
                    playerChoice = Choice.Antman;
                    break;
                }
                if (input == "WO")
                {
                    playerChoice = Choice.Wonderwoman;
                    break;
                }
                if (input == "BL")
                {
                    playerChoice = Choice.Blackwidow;
                    break;
                }
                if (input == "SU")
                {
                    playerChoice = Choice.Superman;
                    break;
                }
                if (input == "TH")
                {
                    playerChoice = Choice.Thanos;
                    break;
                }
                else
                {
                    Console.WriteLine("Sorry! There is no such hero, "
                        +"please try again...");
                }
            } while (true);
            return playerChoice;
        }
    }
}