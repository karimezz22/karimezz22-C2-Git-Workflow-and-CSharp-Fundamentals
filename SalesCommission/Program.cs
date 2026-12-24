// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedValue = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = false;
string errorMessage = "";
if (basicSalary < 0)
{
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedValue < 0)
{
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedValue > grossSales)
{
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    errorMessage = "Error: Monthly target must be greater than zero.";
}
else
{
    isValid = true;

}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedValue;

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

    decimal returnRate = grossSales == 0 ? 0 : (returnedValue / grossSales) * 100;

    decimal deduction = 0m;
    if (returnRate > 10)
    {
        deduction = originalCommission * 0.50m;
    }
    decimal finalCommission = originalCommission - deduction;

    decimal bonus = 0m;
    if (achievementPercentage >= 150 && returnRate <= 5)
    {
        bonus = 2000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + bonus;

    string performanceStatus;
    if (achievementPercentage >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievementPercentage >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievementPercentage >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name : {employeeName}");
    Console.WriteLine($"Basic Salary : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products : {returnedValue:N2} EGP");
    Console.WriteLine($"Net Sales : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement : {achievementPercentage:F2}%");
    Console.WriteLine($"Return Rate : {returnRate:F2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate : {commissionRate * 100:F0}%");
    Console.WriteLine($"Original Commission : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction : {deduction:N2} EGP");
    Console.WriteLine($"Final Commission : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus : {bonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status : {performanceStatus}");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}