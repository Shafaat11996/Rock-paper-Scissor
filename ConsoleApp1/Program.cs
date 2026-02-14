using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        int rounds = 3;

        for (int i = 0; i < rounds; i++)
        {
            int human = GetHumanChoice();
            int computer = random.Next(0, 3);

            // Change 1: Show what the computer picked before showing the result
            string[] choices = { "Rock", "Paper", "Scissors" };
            Console.WriteLine("Computer chose " + choices[computer] + ".");

            CompareResults(human, computer);

            // Change 2: Add a blank line to make the next round easier to read
            Console.WriteLine("-----------------------------------");
        }
    }

    static int GetHumanChoice()
    {
        Console.Write("Choose (R)ock, (P)aper, or (S)icssors: ");
        // Change 3: Added .ToLower() here to make sure "R" or "r" both work
        string userInput = (Console.ReadLine() ?? "").ToLower();

        string[] choices = { "Rock", "Paper", "Scissors" };
        int choiceIndex;

        if (userInput.Trim().StartsWith("r"))
        {
            choiceIndex = 0;
        }
        else if (userInput.Trim().StartsWith("p"))
        {
            choiceIndex = 1;
        }
        else if (userInput.Trim().StartsWith("s"))
        {
            choiceIndex = 2;
        }
        else
        {
            Console.WriteLine("Unknown choice, defaulting to Rock...");
            choiceIndex = 0;
        }

        Console.WriteLine("You chose " + choices[choiceIndex] + "!");
        return choiceIndex;
    }

    static void CompareResults(int human, int computer)
    {
        if (human == computer)
        {
            Console.WriteLine("It's a tie!");
        }
        else if ((human == 0 && computer == 2) ||
                 (human == 1 && computer == 0) ||
                 (human == 2 && computer == 1))
        {
            Console.WriteLine("You win!");
        }
        else
        {
            Console.WriteLine("You lose!");
        }
    }
}