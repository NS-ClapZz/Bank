using System;

namespace BankAccountNS {
    /// <summary>
    /// Bank account demo class.
    /// </summary>
    public class BankAccount {
        public const string DebitAmountExceedsBalanceMessage = "Debit amount exceeds balance";
        public const string DebitAmountLessThanZeroMessage = "Debit amount is less than zero";
        public const string CreditAmountLessThanZeroMessage = "Credit amount is less than zero";

        private readonly string m_customerName;
        private double m_balance;

        private BankAccount() { }

        public BankAccount(string customerName, double balance) {
            m_customerName = customerName;
            m_balance = balance;
        }

        public string CustomerName {
            get { return m_customerName; }
        }

        public double Balance {
            get { return m_balance; }
        }

        /// <summary>
        /// Списывает указанный объём денег со счёта
        /// </summary>
        /// <param name="amount">Объём денег, подлежащий снятию</param>
        /// <exception cref="ArgumentOutOfRangeException">Запрошенная сумма меньше нуля либо больше, чем есть на счету</exception>
        public void Debit(double amount) {
            if (amount > m_balance) {
                throw new ArgumentOutOfRangeException("amount", amount, DebitAmountExceedsBalanceMessage);
            }

            if (amount < 0) {
                throw new ArgumentOutOfRangeException("amount", amount, DebitAmountLessThanZeroMessage);
            }

            m_balance -= amount;
        }

        /// <summary>
        /// Добавляет указанный объём денег на счёт
        /// </summary>
        /// <param name="amount">Объём денег, что будет положен</param>
        /// <exception cref="ArgumentOutOfRangeException">Запрошенная сумма меньше нуля</exception>
        public void Credit(double amount) {
            if (amount < 0) {
                throw new ArgumentOutOfRangeException("amount", amount, CreditAmountLessThanZeroMessage);
            }

            m_balance += amount;
        }

        public static void Main() {
            BankAccount ba = new BankAccount("Mr. Roman Abramovich", 11.99);

            ba.Credit(5.77);
            ba.Debit(11.22);
            Console.WriteLine("Current balance is ${0}", ba.Balance);
            Console.ReadLine();
        }
    }
}
