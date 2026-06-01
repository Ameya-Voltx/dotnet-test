using System;

namespace HelloWorld
{
    
    internal class TempTest
    {
         public static void Main(String[] args)
        {
            
        string[]myItems=["keyboard","mouse","laptop"];

       Console.WriteLine(myItems[1]);


        List<string>list=["Mouse", "Keyboard"];

        foreach(string item in list)
            {
                Console.WriteLine(item);
            }

        }

    }

    
}