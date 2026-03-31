namespace PedraPapelTesoura.ConsoleApp;

class GameRun
{   
    public static bool WinCondition(int userChoice, int cpuChoice)
    {
        if(userChoice == 1 && cpuChoice == 3) return true;
        if(userChoice == 2 && cpuChoice == 1) return true;
        if(userChoice == 3 && cpuChoice == 2) return true; 
        return false;
    }
    public static void WinMsj()
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("CONGRATS YOU WIN!!!");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("PRESS 'ENTER'");
        Console.ResetColor();
        Console.ReadLine();
    }
    public static void LoseMsj()
    {
        Console.WriteLine("==================================================");
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("YOU LOSE!!  :( ");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("CPU WIN!!! ");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("PRESS 'ENTER'");
        Console.ResetColor();
        Console.ReadLine();
    }
    public static void TieMsj()
    {   
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("TIE.!!!");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("PRESS ENTER TO TIE BREAKER!!!");
        Console.ResetColor();
        Console.ReadLine();
    }
}   
