using System.IO;
using System;

class Program
{

    static void Main()

    {
        Console.CancelKeyPress += (s, e) => Environment.Exit(0);
        
        while (true)
        {
            string abvgd = ""; 
            Console.Write("1 - pycache 2-exitt: ");
            abvgd = Console.ReadLine();
            if (abvgd == "1")
            {

                if (Directory.Exists("__pycache__")) 
                    Directory.Delete("__pycache__", true); //esli podpapki est vse ravno ydalit 
                Console.Clear();
            }
            else if (abvgd == "2")
            {
                break;
            }
        }
        Environment.Exit(0);
    }

}
