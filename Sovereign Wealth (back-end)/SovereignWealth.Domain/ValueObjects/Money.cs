using System;

namespace SovereignWealth.Domain.ValueObjects
{
    public record Money
    {
        public decimal Amount { get; init; }
        public string Currency { get; init; }

        protected Money()
        {
            Currency = null!;
        }

        public Money(decimal amount, string currency)
        {
            if (amount < 0) throw new ArgumentException("O valor financeiro não pode ser negativo.");
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
                throw new ArgumentException("A moeda deve conter 3 caracteres padrão ISO.");

            Amount = amount;
            Currency = currency.ToUpper();
        }

        public Money Add(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Não é possível somar {Currency} com {other.Currency} diretamente.");

            return new Money(Amount + other.Amount, Currency);
        }
    }
}