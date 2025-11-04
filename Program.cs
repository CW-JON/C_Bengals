//Prompt:
// For this week, write a console application that does the following:

//  1.) Initializes and populates an array with a series of values. It can be an array of anything - just make sure it has more than 2 or 3 values.
//  2.) Uses a ForEach loop to iterate over those values and display them to the console.

// As always, feel free to get creative. Don't forget to create a Git repository and push your work to GitHub.

int[] Scores = new int[] { 17, 31, 10, 3, 24, 18, 33, 38, 42 };

Console.WriteLine("Here's how many points the Cincinnati Bengals have scored in each game this season:");
foreach (int score in Scores)
{
    Console.WriteLine($"{score} PF");
}

Reset:
Console.WriteLine("How many of the scores do you think resulted in a win?");
int input = Convert.ToInt32(Console.ReadLine());
char response = ' ';

switch (input)
{
    case < 3:
        Console.WriteLine("They are pretty bad, but somehow managed to win more than that.");
        goto ReTry;
    case 3:
        Console.WriteLine("On the money! There were just 3 winning scores.");
        goto Terminus;
    case > 3 and < 10:
        Console.WriteLine("You give too much credit to this team. They didn't have that many.");
        goto ReTry;
    case >= 10:
        Console.WriteLine("Fans have only actually been subjected to 9 games this season.");
        goto ReTry;
}

ReTry:
Console.WriteLine("Try again? (Y/N)");
response = Convert.ToChar(Console.ReadLine());
if (response == 'Y' || response == 'y')
{
    goto Reset;
}

Terminus:
Console.WriteLine("Thanks for playing! Sorry if you're a Bengals fan...");