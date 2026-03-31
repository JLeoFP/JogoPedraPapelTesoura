namespace PedraPapelTesoura.ConsoleApp;

class Player
{   
    public static  int User1()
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
}
