using System.Security.Cryptography;

namespace PedraPapelTesoura.ConsoleApp;

class Computador
{
    public static int Cpu()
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
}
