using FinanceApp.Models;
using Microsoft.VisualBasic;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using Transaction = FinanceApp.Models.Transaction;

namespace FinanceApp.Windows
{
    public class Data
    {
        private string connectionString = "Host=46.191.235.28;Database=pv_521;Username=postgres;Password=1111;Port=5432";
        
        public List<Category> GetCategoriesByType(string type)
        {
            List <Category> categories = new List<Category>();
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM aelina.categories WHERE type = @type";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var category = new Category
                                (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2)
                                );
                            
                            categories.Add(category);
                        }
                    }
                }
            }
            return categories;
        }

        // Добавление транзакции
        public bool AddTransaction(Transaction transaction)
        {
            string query = "INSERT INTO transactions (category_id, amount, description, type, transaction_date) VALUES (@category_id, @amount,@description, @type, @transaction_time)";
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@category_id", transaction.Categoryid);
                        cmd.Parameters.AddWithValue("@amount", transaction.Amount);
                        cmd.Parameters.AddWithValue("@description", transaction.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@type", transaction.Type);
                        cmd.Parameters.AddWithValue("@transaction_date", transaction.TransactionDate);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] {ex.Message}");
                return false;
            }
        }

        public bool AddCategory(Category category)
        {
            string query = "CALL aelina.add_category(@category_name, @type);";
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@category_name",category.CategoryName);
                        cmd.Parameters.AddWithValue("@type", category.Type);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] {ex.Message}");
                return false;
            }
        }
        // Получение всех транзакций
        //public List<Transaction> GetAllTransactions()
        //{
        //}
        //// Получение по типу
        //public List<Transaction> GetTransactionsByType(string type)
        //{

        //}
        //// Подсчёт суммы по типу
        //public decimal GetTotalByType(string type)
        //{

        //}

    }


}
