using _01.BankCalculator.Application.Services;
using _01.BankCalculator.Domain.Entities;
using _01.BankCalculator.Domain.Enums;
using _01.BankCalculator.Domain.ValueObjects;
using _01.BankCalculator.Presentation;

namespace _01.BankCalculator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   Bank Fee Calculator                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Create the fee calculation engine
        var calculator = new FeeCalculationEngine();

        // Example scenario from requirements
        RunExampleScenario(calculator);

        Console.WriteLine("\n\nPress any key to run interactive mode...");
        Console.ReadKey();
        Console.Clear();

        // Interactive mode
        RunInteractiveMode(calculator);
    }

    static void RunExampleScenario(FeeCalculationEngine calculator)
    {
        Console.WriteLine("=== EXAMPLE SCENARIO ===");
        Console.WriteLine("Standard plan");
        Console.WriteLine("Salary transfer: Yes");
        Console.WriteLine("Student: Yes");
        Console.WriteLine("Internal transfers: 5");
        Console.WriteLine("Interbank transfers: 2");
        Console.WriteLine("Instant transfers: 1");
        Console.WriteLine("ATM same bank: 2");
        Console.WriteLine("ATM other bank: 3");
        Console.WriteLine("ATM abroad: 1");
        Console.WriteLine("Card payments: 3");
        Console.WriteLine("Overdraft: 200.00");
        Console.WriteLine("Other fees: 1.50");
        Console.WriteLine("Discounts: 3.00");

        var transactions = new TransactionCounts(
            internalTransfers: 5,
            interbankTransfers: 2,
            instantTransfers: 1,
            atmWithdrawalsSameBank: 2,
            atmWithdrawalsOtherBank: 3,
            atmWithdrawalsAbroad: 1,
            cardPayments: 3
        );

        var clientProfile = new ClientProfile(
            planType: ClientPlanType.Standard,
            hasSalaryTransfer: true,
            isStudent: true,
            transactions: transactions,
            usedOverdraft: new Money(200.00m),
            otherFees: new Money(1.50m),
            discounts: new Money(3.00m)
        );

        var breakdown = calculator.CalculateFeesWithBreakdown(clientProfile);
        breakdown.PrintBreakdown();
    }

    static void RunInteractiveMode(FeeCalculationEngine calculator)
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Interactive Fee Calculator                    ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        try
        {
            // Get client plan with validation
            Console.WriteLine("Select Client Plan:");
            Console.WriteLine("1. Standard (5.99/month)");
            Console.WriteLine("2. Gold (9.99/month)");
            Console.WriteLine("3. Premium (19.99/month)");
            var planChoice = InputValidator.ReadChoice("Enter choice (1-3): ", 1, 3);
            var planType = planChoice switch
            {
                1 => ClientPlanType.Standard,
                2 => ClientPlanType.Gold,
                3 => ClientPlanType.Premium,
                _ => ClientPlanType.Standard
            };

            Console.WriteLine();
            var hasSalaryTransfer = InputValidator.ReadYesNo("Has salary transfer? (y/n): ");
            var isStudent = InputValidator.ReadYesNo("Is student? (y/n): ");

            Console.WriteLine("\n--- Transaction Counts ---");
            var internalTransfers = InputValidator.ReadNonNegativeInt("Internal transfers: ", 10000);
            var interbankTransfers = InputValidator.ReadNonNegativeInt("Interbank transfers: ", 10000);
            var instantTransfers = InputValidator.ReadNonNegativeInt("Instant transfers: ", 10000);
            var atmSameBank = InputValidator.ReadNonNegativeInt("ATM withdrawals (same bank): ", 10000);
            var atmOtherBank = InputValidator.ReadNonNegativeInt("ATM withdrawals (other bank): ", 10000);
            var atmAbroad = InputValidator.ReadNonNegativeInt("ATM withdrawals (abroad): ", 10000);
            var cardPayments = InputValidator.ReadNonNegativeInt("Card payments: ", 10000);

            Console.WriteLine("\n--- Additional Fees ---");
            var overdraft = InputValidator.ReadNonNegativeDecimal("Used overdraft amount: ", 999_999_999.99m);
            var otherFees = InputValidator.ReadNonNegativeDecimal("Other fees: ", 999_999_999.99m);
            var discounts = InputValidator.ReadNonNegativeDecimal("Discounts: ", 999_999_999.99m);

            // Create client profile with validation
            var transactions = new TransactionCounts(
                internalTransfers,
                interbankTransfers,
                instantTransfers,
                atmSameBank,
                atmOtherBank,
                atmAbroad,
                cardPayments
            );

            var profile = new ClientProfile(
                planType,
                hasSalaryTransfer,
                isStudent,
                transactions,
                new Money(overdraft),
                new Money(otherFees),
                new Money(discounts)
            );

            // Calculate and display
            Console.WriteLine();
            var breakdown = calculator.CalculateFeesWithBreakdown(profile);
            breakdown.PrintBreakdown();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n Validation Error: {ex.Message}");
            Console.WriteLine("Please restart the application and try again.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n Unexpected Error: {ex.Message}");
            Console.WriteLine("Please contact support if this issue persists.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}