using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Media;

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
        public string Name
        {
            get { return string.IsNullOrEmpty(Description) ? $"Транзакция #{Id}" : Description; }
        }

        public string Category { get; set; }
        public string Date { get { return TransactionDate.ToString("yyyy-MM-dd HH:mm"); } }
        public string AmountFormatted { get; set; }

        public string Icon => Type == "Доходы" ? "↑" : "↓";

        public Brush IconBackground => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E2126"));

        public Brush IconColor => Type == "Доходы"
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B6FF56"))
            : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4CB1515"));

        public string AmountDisplay => $"{(Type == "Доходы" ? "+" : "-")}{Amount:N0} ₽";

        public Brush AmountColor => Type == "Доходы"
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B6FF56"))
            : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4CB1515"));
    }
}

