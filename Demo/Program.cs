using System;

using System.Threading.Tasks;



class Program
{

























    static async Task Main()// Here asyc marks this method asychorinuos and Task is the return type of this method 
    {
        Console.WriteLine("Starting...");//this line is executes first
        await ProcessDataAsync(); // await is working as non blocking element processes  data async method 
        Console.WriteLine("Completed!");//this will skip and execute after the ProcessDataAsync method is completed 

        //this is the end of the program and it will exit after this line executes
    }

    static async Task ProcessDataAsync() // again it marks the method asychronous and Task is the return type of this method
    {
        Console.WriteLine("Processing...");//this line executes first in this method
        await Task.Delay(2000); // awaits until processes is executed and allows next request to be processed without blocking the thread for 2 seconds
        Console.WriteLine("Work finished.");//this line executes after 2 seconds delay



        // Console.ReadLine();
    }
}
