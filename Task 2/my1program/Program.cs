using System;
//starlyn David Castillo Ledesma 2025-1305
Console.Write("Please enter a number: ");


// Read the input 
string? input = Console.ReadLine();

// Check if the number is even or odd
if (int.TryParse(input, out int number))
{
    if (number % 2 == 0)
    {
        Console.WriteLine($"The number {number} is EVEN.");
    }
    else
    {
        Console.WriteLine($"The number {number} is ODD.");
    }
}

else
{
    // Handle invalid input
    Console.WriteLine("Invalid input. Please ensure you enter a valid  number.");
}




Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();