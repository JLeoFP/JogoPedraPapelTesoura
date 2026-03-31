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
        Console.WriteLine("CONGRATS YOU WIN!!!");
        Console.WriteLine("PRESS 'ENTER'");
        Console.ReadLine();
    }
    public static void LoseMsj()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("YOU LOSE!!  :( ");
        Console.WriteLine("CPU WIN!!! ");
        Console.WriteLine("PRESS 'ENTER'");
        Console.ReadLine();
    }
    public static void TieMsj()
    {
        Console.WriteLine("TIE.!!!");
        Console.WriteLine("PRESS ENTER TO TIE BREAKER!!!");
        Console.ReadLine();
    }
}   
