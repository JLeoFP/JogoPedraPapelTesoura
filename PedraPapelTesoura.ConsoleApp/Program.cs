namespace PedraPapelTesoura.ConsoleApp;
class Program
{
    static void Main(string[] args)
    {   
        Intro();
        do
        {
            int userChoice;
            int cpuChoice;
            do
            { 
                userChoice = Player.User1();
                cpuChoice = Computador.Cpu();

                if(userChoice == cpuChoice)
                    GameRun.TieMsj();
                
            }while(userChoice == cpuChoice);

            if(GameRun.WinCondition(userChoice, cpuChoice))
                GameRun.WinMsj();
            else
                GameRun.LoseMsj();
            
        }while(PlayAgain());
    }

    static void Intro()
    {
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("WELCOME TO THE GAME OF ROCK, PAPER, SCISSORS !!!!");
        Console.ResetColor();
        Console.WriteLine("==================================================");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("PRESS 'ENTER' TO START THE GAME");
        Console.ResetColor();
        Console.ReadLine();
        Console.Clear(); 
    }
    static bool PlayAgain()
    {
        Console.WriteLine("==================================================");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("DO YOU WANT TO PLAY AGAIN?? Y/N");
        string? inputPlayAgain = Console.ReadLine();
        Console.ResetColor();
        if (inputPlayAgain == "Y" || inputPlayAgain == "y")
        {   
            Console.Clear();
            return true;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("THANKS FOR PLAYING!!!");
            Console.WriteLine("SEE YOU NEXT TIME.");
            Console.ReadKey();
            Console.ResetColor();
            return false;
        }
    }
}