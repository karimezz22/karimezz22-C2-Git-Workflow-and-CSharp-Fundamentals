// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;

    decimal achievementPercentage = (netSales / monthlyTarget) * 100;

    decimal commissionRate;

    if (achievementPercentage < 50m)
    {
        commissionRate = 0m;
    }
    else if (achievementPercentage < 100m)
    {
        commissionRate = 0.02m;
    }
    else if (achievementPercentage < 150m)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;

    // ========== REPORT ==========
    Console.WriteLine($"Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine(errorMessage);
}