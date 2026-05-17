using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceApp.Models
{
    public class Transaction
    {
        public int Id { get; private set; }
        public int Categoryid { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }
        public string Type { get; private set; }
        public DateTime TransactionDate { get; private set; }

        public Transaction() { }
        public Transaction(int id, int categoryid, decimal amount, string description, string type, DateTime transactionDate)
        {
            Id = id;
            Categoryid = categoryid;
            Amount = amount;
            Description = description;
            Type = type;
            TransactionDate = transactionDate;
        }
        
    }

}
