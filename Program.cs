using Number_Guessing_Game_Aditya;



int levels;
string input;
int changes = 0;
int numberinput;
int number;
string guests;
string again = "";
bool correctinput = false;

do
{
    do
    {
        style.line();
        style.Info("Welcome to the Number Guessing Game!");
        style.Info("I will give you a number from 1 - 100");
        Console.WriteLine();
        style.Info("Available levels :");
        style.Warning("1. Easy (10 chances)");
        style.Warning("2. Medium (5 chances)");
        style.Warning("3. Hard (3 chances)");
        style.line();
        style.Select("Select levels : ");
        input = Console.ReadLine().Trim();
        levels = Convert.ToInt32(input);

        correctinput = int.TryParse(input, out levels);

        if (levels <= 0 || !correctinput)
        {
            style.Error("please input valid numbers");
        }

    } while (!correctinput);

    switch (levels)
    {
        case 1:
            Console.WriteLine();
            style.Warning("You have selected Easy level, you have 10 chances");
            style.line();
            changes = 10;
            break;
        case 2:
            Console.WriteLine();
            style.Warning("You have selected Medium level, you have 5 chances");
            style.line();
            changes = 5;

            break;
        case 3:
            Console.WriteLine();
            style.Warning("You have selected Hard level, you have 3 chances");
            style.line();
            changes = 3;

            break;
        default:
            Console.WriteLine();
            style.Error("Invalid level selected. Please select a valid level.");
            style.line();
            break;
    }


    Random random = new Random();
    number = random.Next(1, 101);

    do
    {
        style.Select("Enter your guess : ");
        guests = Console.ReadLine().Trim();
        numberinput = Convert.ToInt32(guests);
        correctinput = int.TryParse(guests, out numberinput);
        if (!correctinput)
        {
            style.Error("please input valid numbers");
            continue;
            style.line();

        }
        if (numberinput > number)
        {
            style.Warning("Too high! Try again.");
            changes--;
            style.line();

        }
        else if (numberinput < number)
        {
            style.Warning("Too low! Try again.");
            changes--;
            style.line();

        }
        else
        {
            style.Warning($"Congratulations! You guessed the number {number} correctly!");
        }

        if (numberinput == number || changes == 0)
        {
            style.line();
            style.Select("Play again? (y/n) : ");
            again = Console.ReadLine().Trim();
        }
        if (again == "y")
        {
            again = "y";
        }
        else if (again == "n")
        {
            style.Info("Thank you for playing! Goodbye!");
            return;
        }

    } while (numberinput != number && changes > 0);

    

} while (again == "y");





