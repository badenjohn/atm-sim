// Use decimal to avoid floating-point rounding issues with monetary values.
decimal balance = 100m;

// Store successful transactions for the current session.
List<string> transactionHistory = new List<string>();

while (true)
{
    DisplayMenu();
    var option = Console.ReadLine() ?? "";

    switch (option)
    {
        case "1":
            DisplayBalance(balance);
            break;

        case "2":
            balance = Deposit(balance, transactionHistory);
            break;

        case "3":
            balance = Withdraw(balance, transactionHistory);
            break;

        case "4":
            DisplayTransactionHistory(transactionHistory);
            break;

        case "5":
            Console.WriteLine("Exiting program...");
            return;

        default:
            DisplayError("Invalid option");
            break;
    }

    // Allow the user to read the result before returning to the menu.
    Pause();
}

static void DisplayMenu()
{
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("==============================");
    Console.WriteLine("         ATM BANKING");
    Console.WriteLine("==============================");
    Console.ResetColor();

    Console.WriteLine("Welcome to your account\n");

    Console.WriteLine("[1] Check balance");
    Console.WriteLine("[2] Deposit money");
    Console.WriteLine("[3] Withdraw money");
    Console.WriteLine("[4] Transaction history");
    Console.WriteLine("[5] Exit");

    Console.WriteLine("------------------------------");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Select an option ");
    Console.ResetColor();
}

static void DisplayBalance(decimal balance)
{
    DisplayInfo($"Balance £{balance:F2}");
}

static decimal Deposit(decimal balance, List<string> transactionHistory)
{
    Console.Clear();
    Console.WriteLine("How much money would you like to deposit? £");
    string input = Console.ReadLine() ?? "";

    const decimal MinDeposit = 1m;
    const decimal MaxDeposit = 1000m;

    // Return the unchanged balance if the input cannot be converted.
    if (!decimal.TryParse(input, out decimal amount))
    {
        DisplayError("Invalid number.");
        return balance;
    }

    // Enforce the permitted deposit limits.
    if (amount < MinDeposit || amount > MaxDeposit)
    {
        DisplayError("That's not a valid amount. Try again.");
        return balance;
    }

    // Update the balance and record the transaction only after validation.
    balance += amount;
    transactionHistory.Add($"+£{amount:F2} - Deposit");

    DisplaySuccess($"You've deposited £{amount:F2} into your account.");
    DisplayInfo($"You now have: £{balance:F2}");

    return balance;
}

static decimal Withdraw(decimal balance, List<string> transactionHistory)
{
    Console.Clear();
    Console.WriteLine("How much would you like to withdraw?");
    string input = Console.ReadLine() ?? "";

    const decimal MinWithdrawal = 1m;

    if (!decimal.TryParse(input, out decimal amount))
    {
        DisplayError("Invalid number.");
        return balance;
    }

    // Prevent overdrafts and withdrawals below the minimum amount.
    if (amount > balance || amount < MinWithdrawal)
    {
        DisplayError("Invalid withdrawal amount. Try again.");
        return balance;
    }

    balance -= amount;
    transactionHistory.Add($"-£{amount:F2} - Withdrawal");

    DisplaySuccess($"You withdrew £{amount:F2}.");
    DisplayInfo($"Remaining balance: £{balance:F2}");

    return balance;
}

static void DisplayTransactionHistory(List<string> transactionHistory)
{
    if (transactionHistory.Count == 0)
    {
        DisplayInfo("No transactions found");
    }

    // Distinguish incoming and outgoing transactions by their prefix.
    foreach (string transaction in transactionHistory)
    {
        if (transaction.StartsWith("+"))
        {
            DisplaySuccess(transaction);
        }
        else if (transaction.StartsWith("-"))
        {
            DisplayError(transaction);
        }
    }
}

static void Pause()
{
    Console.WriteLine("\nPress any key to return to the menu...");
    Console.ReadKey(true);

    Console.Clear();
    Console.Write("\u001b[3J");
}

static void DisplayError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void DisplaySuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void DisplayInfo(string message)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(message);
    Console.ResetColor();
}
