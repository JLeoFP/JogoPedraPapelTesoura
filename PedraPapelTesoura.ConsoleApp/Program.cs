using System.Security.Cryptography;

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
                userChoice=Player1();
                cpuChoice=Cpu();

                if(userChoice == cpuChoice)
                {
                    TieMsj();
                    continue;
                }
            }while(userChoice == cpuChoice);

            if(WinCondition(userChoice, cpuChoice))
                WinMsj();
            else
                LoseMsj();
            
        }while(PlayAgain());
    }

    static void Intro()
    {
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.WriteLine("WELCOME TO THE GAME OF ROCK, PAPER, SCISSORS !!!!");
        Console.WriteLine("==================================================");

        Console.WriteLine("PRESS 'ENTER' TO START THE GAME");
        Console.ReadLine();
        Console.Clear(); 
    }
    static bool PlayAgain()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("DO YOU WANT TO PLAY AGAIN?? Y/N");
        string? inputPlayAgain = Console.ReadLine();
        if (inputPlayAgain == "Y" || inputPlayAgain == "y")
        {   
            Console.Clear();
            return true;
        }
        else
        {   
            Console.WriteLine("THANKS FOR PLAYING!!!");
            Console.WriteLine("SEE YOU NEXT TIME.");
            Console.ReadKey();
            return false;
        }
    }
    static int Player1()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("Select your choice:");
        Console.WriteLine("- 1 Rock:");
        Console.WriteLine("- 2 Paper:");
        Console.WriteLine("- 3 Scissors:");
        Console.WriteLine("==================================================");
        
        int userChoice = Convert.ToInt32(Console.ReadLine());
        
        if(userChoice == 1)
        {  
            Console.WriteLine("You selected: Rock");
        }
            if(userChoice == 2)
        {  
            Console.WriteLine("You selected: Paper");
        }
            if(userChoice == 3)
        {  
            Console.WriteLine("You selected: Scissers");
        }
        
        Console.WriteLine("                VS  ");

        return userChoice;
    }
    static int Cpu()
    {
        int cpuChoice = RandomNumberGenerator.GetInt32(1, 4);
            
        if(cpuChoice == 1)
        {  
            Console.WriteLine("CPU selected: Rock");
        }
            if(cpuChoice == 2)
        {  
            Console.WriteLine("CPU selected: Paper");
        }
            if(cpuChoice == 3)
        {  
            Console.WriteLine("CPU selected: Scissers");
        }
        return cpuChoice;
    }
    static bool WinCondition(int userChoice, int cpuChoice)
    {
        if(userChoice == 1 && cpuChoice == 3) return true;
        if(userChoice == 2 && cpuChoice == 1) return true;
        if(userChoice == 3 && cpuChoice == 2) return true; 
        return false;
    }
    static void WinMsj()
    {
        Console.WriteLine("CONGRATS YOU WIN!!!");
        Console.WriteLine("PRESS 'ENTER'");
        Console.ReadLine();
    }
     static void LoseMsj()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("YOU LOSE!!  :( ");
        Console.WriteLine("CPU WIN!!! ");
        Console.WriteLine("PRESS 'ENTER'");
        Console.ReadLine();
    }
    static void TieMsj()
    {
        Console.WriteLine("TIE.!!!");
        Console.WriteLine("PRESS ENTER TO TIE BREAKER!!!");
        Console.ReadLine();
    }
}