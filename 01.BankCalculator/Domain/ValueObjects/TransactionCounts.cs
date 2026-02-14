namespace _01.BankCalculator.Domain.ValueObjects;

public readonly struct TransactionCounts
{
    private const int MaxTransactionsPerType = 10000;

    public int InternalTransfers { get; }
    public int InterbankTransfers { get; }
    public int InstantTransfers { get; }
    public int AtmWithdrawalsOtherBank { get; }
    public int AtmWithdrawalsAbroad { get; }
    public int CardPayments { get; }

    public TransactionCounts(
        int internalTransfers,
        int interbankTransfers,
        int instantTransfers,
        int atmWithdrawalsSameBank,
        int atmWithdrawalsOtherBank,
        int atmWithdrawalsAbroad,
        int cardPayments)
    {
        ValidateTransactionCount(internalTransfers, nameof(internalTransfers));
        ValidateTransactionCount(interbankTransfers, nameof(interbankTransfers));
        ValidateTransactionCount(instantTransfers, nameof(instantTransfers));
        ValidateTransactionCount(atmWithdrawalsSameBank, nameof(atmWithdrawalsSameBank));
        ValidateTransactionCount(atmWithdrawalsOtherBank, nameof(atmWithdrawalsOtherBank));
        ValidateTransactionCount(atmWithdrawalsAbroad, nameof(atmWithdrawalsAbroad));
        ValidateTransactionCount(cardPayments, nameof(cardPayments));

        InternalTransfers = internalTransfers;
        InterbankTransfers = interbankTransfers;
        InstantTransfers = instantTransfers;
        AtmWithdrawalsOtherBank = atmWithdrawalsOtherBank;
        AtmWithdrawalsAbroad = atmWithdrawalsAbroad;
        CardPayments = cardPayments;
    }

    private static void ValidateTransactionCount(int count, string parameterName)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count, parameterName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaxTransactionsPerType, parameterName);
    }
}

