Console.WriteLine("Customer Billing Summary");
Console.WriteLine("------------------------");


string customerName = "ABC Manufacturing Ltd";
string accountCode = "ACC1001";
string mpan = "1234567890123";


int contractCount = 3;
decimal unitRate = 28.75m;
decimal unitsConsumed = 1500m;
decimal standingCharge = 45.50m;
decimal vatRate = 20m;


bool isContractActive = true;


decimal energyCharge = unitRate * unitsConsumed;
decimal vatAmount = energyCharge * vatRate / 100;
decimal totalAmount = energyCharge + vatAmount + standingCharge;


Console.WriteLine($"Customer Name: {customerName}");
Console.WriteLine($"Account Code: {accountCode}");
Console.WriteLine($"MPAN: {mpan}");
Console.WriteLine($"Contract Count: {contractCount}");
Console.WriteLine($"Unit Rate: £{unitRate}");
Console.WriteLine($"Units Consumed: {unitsConsumed}");
Console.WriteLine($"Standing Charge: £{standingCharge}");
Console.WriteLine($"VAT Rate: {vatRate}%");
Console.WriteLine($"Energy Charge: £{energyCharge}");
Console.WriteLine($"VAT Amount: £{vatAmount}");
Console.WriteLine($"Total Amount: £{totalAmount}");
Console.WriteLine($"Contract Active: {isContractActive}");
