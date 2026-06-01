/*
Your program should:

Store customer name.
Store account code.
Store MPAN.
Store unit rate.
Store units consumed.
Store VAT rate.
Validate VAT rate:
VAT rate must be between 5 and 20.
Calculate:
Energy charge = unit rate × units consumed
VAT amount = energy charge × VAT rate / 100
Final amount = energy charge + VAT amount
Print the billing summary.

Expected output example:

Billing Summary
---------------
Customer Name: ABC Manufacturing Ltd
Account Code: ACC1001
MPAN: 1234567890123
Energy Charge: £43125.00
VAT Amount: £8625.00
Final Amount: £51750.00
*/

Console.WriteLine("Billing Summary");
Console.WriteLine("----------------");

string customerName="ABC Manufacturing Limited";
string accountCode="ACC101";
string MPAN="1234567890123";
decimal unitRate=21.75m;
decimal unitsConsumed;
decimal vatRate;


Console.WriteLine("Enter Units Consumed:");
string input = Console.ReadLine();
if(!decimal.TryParse(input, out unitsConsumed))
{
    Console.WriteLine("Invalid Number enterd for units consumed");
    return;
}

Console.WriteLine("Enter VAT Rate:");
vatRate=Convert.ToDecimal(Console.ReadLine());

bool isVatRateValid = vatRate >= 5m && vatRate <= 20m;

if(isVatRateValid){

decimal energyCharge=unitRate*unitsConsumed;
decimal vatAmount=energyCharge*vatRate/100;
decimal finalAmount=energyCharge+vatAmount;


Console.WriteLine("Customer Name : "+customerName);
Console.WriteLine("Account Code : "+accountCode);
Console.WriteLine("MPAN : "+MPAN);
Console.WriteLine("Energy Charge : "+ energyCharge);
Console.WriteLine("VAT Amount : "+ vatAmount);
Console.WriteLine("Final Amount : "+finalAmount);
}
else
{
    Console.WriteLine("VAT Rate must be between 5 and 20");
}