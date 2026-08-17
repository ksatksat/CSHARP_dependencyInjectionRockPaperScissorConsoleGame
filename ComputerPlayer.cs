namespace DepInjSimpGame//DISimpGame
{
    public class ComputerPlayer : IPlayer
    {
        Random rnd = new Random();
        public Choice GetChoice()
        {
            Choice computerChoce = (Choice)rnd.Next(0, 7);
            return computerChoce;
        }
    }
}
/*
drob = 3.78
print(str(drob))
*/