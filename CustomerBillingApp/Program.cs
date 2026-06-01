Console.WriteLine("Customer Billing Summary");

string customerName ="Voltx Power Ltd";
string accountCode = "ACC1001";
double MPAN = 1234567890123d;
int contractCount= 3;
decimal unitRate= 28.75m;
decimal unitsConsumed=1500m;
decimal totalAmount= unitRate*unitsConsumed;
bool isContractActive =true;

Console.WriteLine("-----------------");
Console.WriteLine($"Customer Name:{customerName}");
Console.WriteLine($"Account Code:{accountCode}");
Console.WriteLine($"MPAN:{MPAN}");
Console.WriteLine($"Contract Count :{contractCount}");
Console.WriteLine($"Unit Rate:£{unitRate}");
Console.WriteLine($"Units Consumed:{unitsConsumed}");
Console.WriteLine($"Total Amount:£{totalAmount}");
Console.WriteLine($"Contract Active:{isContractActive}");


/*
Customer Billing Summary
------------------------
Customer Name: Voltx Power Ltd
Account Code: ACC1001
MPAN: 1234567890123
Contract Count: 3
Unit Rate: £28.75
Units Consumed: 1500
Total Amount: £43125.00
Contract Active: True
*/
