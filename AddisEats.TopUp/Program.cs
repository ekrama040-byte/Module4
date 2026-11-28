var topUps = new List<(string Name, string Network, decimal Amount, decimal Bonus, decimal FinalTotal)>();
const int totalCustomers = 5;

Console.WriteLine("=== AddisEats TeleBirr Top-Up Calculator ===");

for (int i = 1; i <= totalCustomers; i++)
{
    Console.WriteLine($"\n--- Top-Up #{i} ---");

    // 1. Capture customer name (safe against null/empty input)
    string name = "";
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.Write("Customer Name: ");
        name = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty. Please try again.");
        }
    }

    // 2. Capture network
    Console.Write("Network (Ethio Telecom / Safaricom): ");
    string network = Console.ReadLine()?.Trim() ?? "";

    // 3. Capture and validate amount (must be > 0 and <= 5000)
    decimal amount = 0m;
    while (true)
    {
        Console.Write("Amount (ETB): ");
        string? rawAmount = Console.ReadLine();

        if (decimal.TryParse(rawAmount, out amount) && amount > 0m && amount <= 5000m)
        {
            break;
        }

        Console.WriteLine("Invalid amount. Enter a number greater than 0 and up to 5,000 ETB.");
    }

    // 4. Calculate bonus using a switch expression
    decimal bonusRate = network.ToLowerInvariant() switch
    {
        "ethio telecom" => 0.05m,
        "safaricom" => 0.03m,
        _ => 0m
    };

    decimal bonus = amount * bonusRate;

    if (amount >= 1000m)
    {
        bonus += 20m;
    }

    decimal finalTotal = amount + bonus;
    topUps.Add((name, network, amount, bonus, finalTotal));
}

// 5. Print aligned summary table
Console.WriteLine("\n===============================================================================");
Console.WriteLine($"{"Customer",-18} {"Network",-16} {"Amount",12} {"Bonus",12} {"Total",14}");
Console.WriteLine("-------------------------------------------------------------------------------");

decimal grandAmount = 0m;
decimal grandBonus = 0m;
decimal grandTotal = 0m;

foreach (var item in topUps)
{
    Console.WriteLine($"{item.Name,-18} {item.Network,-16} {item.Amount,12:N2} {item.Bonus,12:N2} {item.FinalTotal,14:N2}");
    grandAmount += item.Amount;
    grandBonus += item.Bonus;
    grandTotal += item.FinalTotal;
}

Console.WriteLine("-------------------------------------------------------------------------------");
Console.WriteLine($"{"GRAND TOTAL",-35} {grandAmount,12:N2} {grandBonus,12:N2} {grandTotal,14:N2}");
Console.WriteLine("===============================================================================");
