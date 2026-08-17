using System;
namespace DepInjSimpGame
{
    class Program
    {
        static void Main(string[] args)
        {
            //you can make esaly change players in this constructor type dependency injection
            //GameManager gm = new GameManager(new ComputerPlayer(), new ComputerPlayer());
            //GameManager gm = new GameManager(new HumanPlayer(), new HumanPlayer());
            //GameManager gm = new GameManager(new HumanPlayer(), new ComputerPlayer());
            GameManager gm;
            do
            {
                Console.WriteLine("Choose the type of game (cc),(hc),(hh). "
                    +"\nTypes of game: \n(cc)Computer vs Computer"
                    +"\n(hc)Human vs Computer\n(hh)Human vs Human");
                string input = Console.ReadLine().ToUpper();
                if (input == "CC")
                {
                    gm = new GameManager(new ComputerPlayer(), new ComputerPlayer());
                    Console.WriteLine("You choose Computer vs Computer.");
                    break;
                }
                if (input == "HC")
                {
                    gm = new GameManager(new HumanPlayer(), new ComputerPlayer());
                    Console.WriteLine("You choose Human vs Computer.");
                    break;
                }
                if (input == "HH")
                {
                    gm = new GameManager(new HumanPlayer(), new HumanPlayer());
                    Console.WriteLine("You choose Human vs Human.");
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong input. You can type only : "
                        +"(cc),(hc),(hh). Please try again...");
                }
            } while (true);
            do
            {
                RoundResult result = gm.PlayRound();
                if (result == RoundResult.Player_1_wins)
                {
                    Console.WriteLine("Player 1 Wins !");
                }
                else if (result == RoundResult.Player_2_wins)
                {
                    Console.WriteLine("Player 2 Wins !");
                }
                else
                {
                    Console.WriteLine("It's Draw !");
                }
                Console.WriteLine("Do you want to play again (y/any other key) ?");
            } while (Console.ReadLine().ToUpper() == "Y");
            Console.WriteLine("Exitting from game ... ");
        }
    }
}