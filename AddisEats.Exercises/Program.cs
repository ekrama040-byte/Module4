string myName = "Ekram Ahmed Hassen";
string formattedDate = DateTime.Now.ToString("dd MMM yyyy");

Console.WriteLine(myName);
Console.WriteLine(formattedDate);
Console.WriteLine("CodeOps Module 4 — .NET track");

int orderId = 1042;
long deliveryDistanceMeters = 4500L;
double rating = 4.8;
float prepTimeMinutes = 18.5f;
decimal itemPriceEtb = 350.00m;
bool isDelivered = true;
char currencySymbol = 'Br'[0]; // or 'B' for Birr
byte itemQuantity = 2;
short restaurantId = 15;

Console.WriteLine($"{orderId.GetType().Name}: {orderId}");
Console.WriteLine($"{deliveryDistanceMeters.GetType().Name}: {deliveryDistanceMeters}");
Console.WriteLine($"{rating.GetType().Name}: {rating}");
Console.WriteLine($"{prepTimeMinutes.GetType().Name}: {prepTimeMinutes}");
Console.WriteLine($"{itemPriceEtb.GetType().Name}: {itemPriceEtb}");
Console.WriteLine($"{isDelivered.GetType().Name}: {isDelivered}");
Console.WriteLine($"{currencySymbol.GetType().Name}: {currencySymbol}");
Console.WriteLine($"{itemQuantity.GetType().Name}: {itemQuantity}");
Console.WriteLine($"{restaurantId.GetType().Name}: {restaurantId}");

decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine($"Subtotal: {subtotal,10:N2}");
Console.WriteLine($"Delivery: {deliveryFee,10:N2}");
Console.WriteLine($"Total:    {total,10:N2}");

int intDivision = 7 / 2;
decimal decimalDivision = (decimal)7 / 2;

Console.WriteLine($"Integer division (7 / 2): {intDivision}");
Console.WriteLine($"Decimal division ((decimal)7 / 2): {decimalDivision}");

// I would use decimal division because splitting money requires exact fractional cents rather than truncating whole currency units.
// Value types store independent copies of their data; changing one does not affect the other.
int originalScore = 10;
int copiedScore = originalScore;
copiedScore = 25;

Console.WriteLine($"originalScore: {originalScore}");
Console.WriteLine($"copiedScore:   {copiedScore}");

// Reference types store a reference to the same object in memory; modifying through one variable affects both.
List<string> originalOrder = new List<string> { "Doro Wat", "Injera" };
List<string> copiedOrder = originalOrder;
copiedOrder.Add("Shiro");

Console.WriteLine($"originalOrder: {string.Join(", ", originalOrder)}");
Console.WriteLine($"copiedOrder:   {string.Join(", ", copiedOrder)}");
string? promoCode = null;

// 1. Explicit null check
if (promoCode != null)
{
    Console.WriteLine($"Explicit check length: {promoCode.Length}");
}
else
{
    Console.WriteLine("Explicit check length: 0");
}

// 2. Null-coalescing operator (??)
int lengthWithCoalescing = (promoCode ?? "").Length;
Console.WriteLine($"Null-coalescing (??) length: {lengthWithCoalescing}");

// 3. Null-conditional operator (?.)
int? lengthWithConditional = promoCode?.Length;
Console.WriteLine($"Null-conditional (?.) length: {lengthWithConditional ?? 0}");

Console.Write("Enter an ETB amount: ");
string? input = Console.ReadLine();

if (decimal.TryParse(input, out decimal amount) && amount > 0)
{
    Console.WriteLine($"Valid amount: ETB {amount:N2}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a positive number.");
}
