/*
 * *Class Name: Banking App
 * Version 1
 * Author: Caolan Fuller
 */

void BuildBankingApp()
{
    double accountBalance = 0;

    while (true) // Loop back to menu after each action
    {
        Console.Clear(); // Optional: clears the console for a clean look
        Console.WriteLine("Please choose an option");
        Console.WriteLine("=======================");
        Console.WriteLine("1 - Deposit or withdraw funds");
        Console.WriteLine("2 - View current account information");
        Console.WriteLine("3 - Exit");
        Console.WriteLine("Please choose an option (1-3):");

        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            Console.WriteLine("1 - Deposit funds");
            Console.WriteLine("2 - Withdraw funds");
            Console.WriteLine("Please choose an option (1-2):");

            int choice2 = Convert.ToInt32(Console.ReadLine());

            if (choice2 == 1)
            {
                Console.WriteLine("How much would you like to deposit?");
                Console.WriteLine("Enter amount including pence using a decimal point.");

                double depositAmount = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Your original account balance was " + accountBalance);
                accountBalance += depositAmount;
                Console.WriteLine("Your new account balance is " + accountBalance);
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ReadKey();
            }
            else if (choice2 == 2)
            {
                Console.WriteLine("How much would you like to withdraw?");
                Console.WriteLine("Enter amount including pence using a decimal point.");

                double withdrawAmount = Convert.ToDouble(Console.ReadLine());

                if (withdrawAmount > accountBalance)
                {
                    Console.WriteLine("Insufficient funds.");
                }
                else
                {
                    Console.WriteLine("Your original account balance was " + accountBalance);
                    accountBalance -= withdrawAmount;
                    Console.WriteLine("Your new account balance is " + accountBalance);
                }
                Console.WriteLine("Press any key to return to the main menu...");
                Console.ReadKey();
            }
        }
        else if (choice == 2)
        {
            Console.WriteLine("Your current account balance is: " + accountBalance);
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
        else if (choice == 3)
        {
            Console.WriteLine("Goodbye!");
            break; // exit the loop and end the app
        }
        else
        {
            Console.WriteLine("Invalid option.");
            Console.ReadKey();
        }
    }
}
BuildBankingApp();
