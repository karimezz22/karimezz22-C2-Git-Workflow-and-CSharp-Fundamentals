// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedValue = 6000m;
decimal monthlyTarget = 120000m;

// ========== CONSTANTS ==========
const decimal MinimumAchievement = 50m;
const decimal TargetAchievement = 100m;
const decimal OutstandingAchievement = 150m;

const decimal NoCommissionRate = 0m;
const decimal BelowTargetCommissionRate = 0.02m;
const decimal TargetCommissionRate = 0.05m;
const decimal OutstandingCommissionRate = 0.08m;

const decimal ReturnPenalty = 10m;
const decimal ReturnPenaltyRate = 0.50m;

const decimal BonusReturn = 5m;
const decimal PerformanceBonusAmount = 2000m;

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
    string performanceStatus;

    if (achievementPercentage < MinimumAchievement)
    {
        commissionRate = NoCommissionRate;
        performanceStatus = "Needs Improvement";
    }
    else if (achievementPercentage < TargetAchievement)
    {
        commissionRate = BelowTargetCommissionRate;
        performanceStatus = "Below Target";
    }
    else if (achievementPercentage < OutstandingAchievement)
    {
        commissionRate = TargetCommissionRate;
        performanceStatus = "Target Achieved";
    }
    else
    {
        commissionRate = OutstandingCommissionRate;
        performanceStatus = "Outstanding";
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = grossSales == 0 ? 0 : (returnedValue / grossSales) * 100;

    decimal deduction = 0m;
    if (returnRate > ReturnPenalty)
    {
        deduction = originalCommission * ReturnPenaltyRate;
    }
    decimal finalCommission = originalCommission - deduction;

    decimal bonus = 0m;
    if (achievementPercentage >= OutstandingAchievement && returnRate <= BonusReturn)
    {
        bonus = PerformanceBonusAmount;
    }

    decimal finalCompensation = basicSalary + finalCommission + bonus;

    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");

    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");

    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Gross Sales            : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products      : {returnedValue:N2} EGP");
    Console.WriteLine($"Net Sales              : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target         : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement     : {achievementPercentage:F2}%");
    Console.WriteLine($"Return Rate            : {returnRate:F2}%");

    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Commission Rate        : {commissionRate * 100m:F0}%");
    Console.WriteLine($"Original Commission    : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction   : {deduction:N2} EGP");
    Console.WriteLine($"Final Commission       : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus      : {bonus:N2} EGP");

    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Final Compensation     : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status     : {performanceStatus}");

    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}