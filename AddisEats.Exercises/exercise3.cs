decimal DeliveryFee(string area, bool isVip = false) => isVip ? 0m : area.ToLowerInvariant() switch
{
    "bole" => 60m,
    "kazanchis" => 50m,
    "piassa" => 70m,
    _ => 80m
};

// 1. Positional arguments
Console.WriteLine($"Positional (Bole, false): {DeliveryFee("Bole", false)} ETB");

// 2. Named arguments
Console.WriteLine($"Named (isVip: true, area: Kazanchis): {DeliveryFee(isVip: true, area: "Kazanchis")} ETB");

// 3. Relying on default (isVip defaults to false)
Console.WriteLine($"Default (Piassa): {DeliveryFee("Piassa")} ETB");
void Describe(int id) => Console.WriteLine($"Chosen overload: int ({id})");
void Describe(string name) => Console.WriteLine($"Chosen overload: string ({name})");
void Describe(decimal price) => Console.WriteLine($"Chosen overload: decimal ({price:N2} ETB)");

// Fourth overload differing ONLY by return type (commented out so the project compiles):
// string Describe(int id) => $"Chosen overload: int ({id})";

/*
 * Recorded Compiler Error:
 * error CS0111: Type 'Program' already defines a member called 'Describe' with the same parameter types
 */

Describe(101);
Describe("Doro Wat");
Describe(450.50m);
