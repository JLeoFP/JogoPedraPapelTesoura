using System.Security.Cryptography;
using System.Xml;

namespace PedraPapelTesoura.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {   
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.WriteLine("WELCOME TO THE GAME OF ROCK, PAPER, SCISSORS !!!!");
        Console.WriteLine("==================================================");

        Console.WriteLine("PRESS 'ENTER' TO START THE GAME");
        Console.ReadLine();
        Console.Clear();
        
        bool exeGame = true;
        do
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
            
            //win condition..

            if(userChoice == cpuChoice)
            {
                Console.WriteLine("TIE.!!!");
                Console.WriteLine("PRESS ENTER TO TIE BREAKER!!!");
                Console.ReadLine();
                continue;
            }
            //rock mode

            if(userChoice == 1 && cpuChoice  == 3)
            {
                Console.WriteLine("CONGRATS YOU WIN!!!");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }
            else if(userChoice == 1 && cpuChoice == 2)
            {
                Console.WriteLine("YOU LOSE!!! CPU WIN!!! ");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }
            //Paper mode

            if(userChoice == 2 && cpuChoice  == 1)
            {
                Console.WriteLine("CONGRATS YOU WIN!!!");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }
            else if(userChoice == 2 && cpuChoice == 3)
            {
                Console.WriteLine("YOU LOSE!!! CPU WIN!!! ");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }
            //Scissors mode

            if(userChoice == 3 && cpuChoice  == 2)
            {
                Console.WriteLine("CONGRATS YOU WIN!!!");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }
            else if(userChoice == 3 && cpuChoice == 3)
            {
                Console.WriteLine("YOU LOSE!!! CPU WIN!!! ");
                Console.WriteLine("PRESS 'ENTER'");
                Console.ReadLine();
            }


            Console.WriteLine("==================================================");
            Console.WriteLine("DO YOU WANT TO PLAY AGAIN?? Y/N");
            string? inputPlayAgain = Console.ReadLine();
            if (inputPlayAgain == "Y" || inputPlayAgain == "y")
            {
                exeGame = true;
                Console.Clear();
            }
            else
            {   
                Console.WriteLine("THANKS FOR PLAYING!!!");
                Console.WriteLine("SEE YOU NEXT TIME.");
                Console.ReadKey();
                exeGame = false;
            }
            

        }while(exeGame);

    }
}
