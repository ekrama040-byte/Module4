using AddisEats.Catalog;

// ============================================================================
// EXERCISE 1: DeliveryFee with switch expression, positional, named & default
// ============================================================================
Console.WriteLine("=== Exercise 1: DeliveryFee ===");

decimal DeliveryFee(string area, bool isVip = false) => isVip ? 0m : area.ToLowerInvariant() switch
{
    "bole" => 60m,
    "kazanchis" => 50m,
    "piassa" => 70m,
    _ => 80m
};

Console.WriteLine($"Positional: {DeliveryFee("Bole", false)} ETB");
Console.WriteLine($"Named:      {DeliveryFee(isVip: true, area: "Kazanchis")} ETB");
Console.WriteLine($"Default:    {DeliveryFee("Piassa")} ETB");

// ============================================================================
// EXERCISE 2: Describe overloads + recorded return-type compiler error
// ============================================================================
Console.WriteLine("\n=== Exercise 2: Method Overloads ===");

void Describe(int id) => Console.WriteLine($"Chosen overload: int -> {id}");
void Describe(string name) => Console.WriteLine($"Chosen overload: string -> {name}");
void Describe(decimal price) => Console.WriteLine($"Chosen overload: decimal -> {price:N2} ETB");

// Fourth overload differing ONLY by return type:
// string Describe(int id) => $"Chosen overload: int -> {id}";
// Compiler Error Recorded:
// error CS0111: Type 'Program' already defines a member called 'Describe' with the same parameter types

Describe(101);
Describe("Doro Wat");
Describe(480.50m);

// ============================================================================
// EXERCISE 3: Restaurant (init-only Id, settable Name, computed DisplayName)
// ============================================================================
Console.WriteLine("\n=== Exercise 3: Restaurant ===");

var restaurant = new Restaurant { Id = 1, Name = "Yod Abyssinia", Area = "Bole" };
Console.WriteLine($"Initial DisplayName: {restaurant.DisplayName}");

restaurant.Name = "2000 Habesha";
Console.WriteLine($"Updated DisplayName: {restaurant.DisplayName}");

// Proving Id is init-only (uncommenting below causes CS8852):
// restaurant.Id = 99; // error CS8852: Init-only property or indexer 'Restaurant.Id' can only be assigned in an object initializer

// ============================================================================
// EXERCISE 4: record vs class equality
// ============================================================================
Console.WriteLine("\n=== Exercise 4: Record vs Class Equality ===");

var rec1 = new Customer("Selam", "0911223344");
var rec2 = new Customer("Selam", "0911223344");
Console.WriteLine($"Record equality (rec1 == rec2): {rec1 == rec2}");

var cls1 = new CustomerClass { Name = "Selam", Phone = "0911223344" };
var cls2 = new CustomerClass { Name = "Selam", Phone = "0911223344" };
Console.WriteLine($"Class equality  (cls1 == cls2): {cls1 == cls2}");

// Records compare values of their properties, whereas classes compare whether both variables point to the same object reference in memory.

// ============================================================================
// EXERCISE 5: Single LINQ chains on List<Order>
// ============================================================================
Console.WriteLine("\n=== Exercise 5: LINQ Chains ===");

var baseTime = new DateTime(2026, 11, 28, 12, 0, 0);
var orders = Enumerable.Range(1, 25)
    .Select(i => new Order(
        Id: i,
        CustomerName: $"Customer_{26 - i:D2}",
        Area: i % 2 == 0 ? "Bole" : "Kazanchis",
        TotalEtb: 400m + (i * 25m),
        CreatedAt: baseTime.AddMinutes(i * 10)
    ))
    .ToList();

// 1. Orders in Bole over 500 ETB
var boleOver500 = orders
    .Where(o => o.Area == "Bole" && o.TotalEtb > 500m)
    .ToList();

// 2. Every customer name sorted alphabetically
var sortedNames = orders
    .Select(o => o.CustomerName)
    .OrderBy(name => name)
    .ToList();

// 3. Total ETB revenue for Kazanchis
decimal kazanchisRevenue = orders
    .Where(o => o.Area == "Kazanchis")
    .Sum(o => o.TotalEtb);

// 4. Page 3 at 10 per page, newest first
var page3NewestFirst = orders
    .OrderByDescending(o => o.CreatedAt)
    .Skip(20)
    .Take(10)
    .ToList();

Console.WriteLine($"Bole orders > 500 ETB: {boleOver500.Count}");
Console.WriteLine($"First 3 sorted names:  {string.Join(", ", sortedNames.Take(3))}");
Console.WriteLine($"Kazanchis revenue:     {kazanchisRevenue:N2} ETB");
Console.WriteLine($"Page 3 count (newest): {page3NewestFirst.Count} (IDs: {string.Join(", ", page3NewestFirst.Select(o => o.Id))})");

// ============================================================================
// EXERCISE 6: IDiscountPolicy + 3 implementations without changing consumer
// ============================================================================
Console.WriteLine("\n=== Exercise 6: IDiscountPolicy ===");

decimal ApplyDiscount(decimal amount, IDiscountPolicy policy) => policy.Apply(amount);

Console.WriteLine($"10% off 600 ETB:    {ApplyDiscount(600m, new TenPercentDiscountPolicy()):N2} ETB");
Console.WriteLine($"50 ETB off 600 ETB: {ApplyDiscount(600m, new FlatFiftyDiscountPolicy()):N2} ETB");
Console.WriteLine($"25% VIP off 600:    {ApplyDiscount(600m, new VipQuarterOffPolicy()):N2} ETB");

// ============================================================================
// EXERCISE 7: ArgumentException & try / catch / finally proof
// ============================================================================
Console.WriteLine("\n=== Exercise 7: try / catch / finally Proof ===");

// Run 1: Does NOT throw
try
{
    PaymentValidator.Charge(300m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}
finally
{
    Console.WriteLine("Finally block executed (no exception thrown).");
}

// Run 2: DOES throw
try
{
    PaymentValidator.Charge(-50m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}
finally
{
    Console.WriteLine("Finally block executed (after ArgumentException thrown).");
}
