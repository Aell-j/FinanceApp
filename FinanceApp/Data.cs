using FinanceApp.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Windows;
using Transaction = FinanceApp.Models.Transaction;

namespace FinanceApp.Windows
{
    public class Data
    {
        private string connectionString =
            "Host=46.191.235.28;Database=pv_521;Username=postgres;Password=1111;Port=5432";

        // Получение категории по типу
        public List<Category> GetCategoriesByType(string type)
        {
            List<Category> categories = new List<Category>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT * FROM aelina.categories WHERE type = @type";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2)
                            ));
                        }
                    }
                }
            }

            return categories;
        }

        // Добавление транзакции
        public bool AddTransaction(Transaction transaction)
        {
            string query = @"INSERT INTO aelina.transactions (category_id, amount, description, type, transaction_date) 
                     VALUES (@category_id, @amount, @description, @type, @transaction_date)";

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

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}");
                return false;
            }
        }

        // Удаление транзакции
        public bool DeleteTransaction(int id)
        {
            string query = @"DELETE FROM aelina.transactions WHERE id = @id";

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[DB ERROR] {ex.Message}");
                return false;
            }
        }
        
        // Реадктирование транзакции
        public bool EditTransaction(Transaction transaction)
        {
            string query = @"
                UPDATE aelina.transactions
                SET category_id = @category_id, amount = @amount, description = @description,
                type = @type, transaction_date = @transaction_date
                WHERE id = @id";

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", transaction.Id);
                        cmd.Parameters.AddWithValue("@category_id", transaction.Categoryid);
                        cmd.Parameters.AddWithValue("@amount", transaction.Amount);
                        cmd.Parameters.AddWithValue("@description", transaction.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@type", transaction.Type);
                        cmd.Parameters.AddWithValue("@transaction_date", transaction.TransactionDate);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[DB ERROR] {ex.Message}");
                return false;
            }
        }

        // Добавление категории
        public bool AddCategory(Category category)
        {
            string query = @"INSERT INTO aelina.categories(category_name, type) VALUES(@category_name, @type)";

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@category_name", category.CategoryName);
                        cmd.Parameters.AddWithValue("@type", category.Type);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[DB ERROR] {ex.Message}");
                return false;
            }
        }

        //Удаление категории
        public bool DeleteCategory(int id)
        {
            string query = @"DELETE FROM aelina.categories WHERE id = @id";

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[DB ERROR] {ex.Message}");
                return false;
            }
        }

        //Получение Всех транзакций
        public List<Transaction> GetAllTransactions(string sort = "date", string sortOrder = "desc")
        {
            List<Transaction> transactions = new List<Transaction>();

            string query = "";

            if (sort == "date" && sortOrder == "desc")
                query = "SELECT * FROM aelina.transactions ORDER BY transaction_date DESC";
            else if (sort == "date" && sortOrder == "asc")
                query = "SELECT * FROM aelina.transactions ORDER BY transaction_date ASC";
            else if (sort == "amount" && sortOrder == "desc")
                query = "SELECT * FROM aelina.transactions ORDER BY amount DESC";
            else if (sort == "amount" && sortOrder == "asc")
                query = "SELECT * FROM aelina.transactions ORDER BY amount ASC";
            else if (sort == "category" && sortOrder == "desc")
                query = "SELECT c.category_name, t.amount, t.description, t.type, t.transaction_date FROM aelina.transactions t " +
                    "JOIN aelina.categories c ON c.id = t.category_id ORDER BY category_id DESC";
            else if (sort == "category" && sortOrder == "asc")
                query = "SELECT c.category_name, t.amount, t.description, t.type, t.transaction_date FROM aelina.transactions t " +
                    "JOIN aelina.categories c ON c.id = t.category_id ORDER BY category_id ASC";
            else if (sort == "type" && sortOrder == "desc")
                query = "SELECT * FROM aelina.transactions ORDER BY type DESC";
            else if (sort == "type" && sortOrder == "asc")
                query = "SELECT * FROM aelina.transactions ORDER BY type ASC";
            else
                query = "SELECT * FROM Transactions ORDER BY Date DESC";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var transaction = new Transaction(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetDecimal(2),
                            reader.IsDBNull(3) ? null : reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDateTime(5)
                        );

                        transaction.Category =
                            reader.IsDBNull(6) ? "Без категории" : reader.GetString(6);

                        transactions.Add(transaction);
                    }
                }
            }

            return transactions;
        }

        // Получение Суммы по типу
        public decimal GetTotalByType(string type)
        {
            string query = @"SELECT SUM(amount) FROM aelina.transactions WHERE type = @type";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);

                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                        return 0;

                    return Convert.ToDecimal(result);
                }
            }
        }

        // Получение суммы по категории
        public decimal GetTotalByCategory(int id)
        {
            string query = @"SELECT SUM(amount) FROM aelina.transactions WHERE category_id = @id";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    object result = cmd.ExecuteScalar();

                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }

        // Получение транзакции по айди
        public Transaction GetTransactionById(int id)
        {
            string query = @"
                SELECT t.*, c.category_name
                FROM aelina.transactions t
                LEFT JOIN aelina.categories c ON t.category_id = c.id
                WHERE t.id = @id";

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var transaction = new Transaction(
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetDecimal(2),
                                reader.IsDBNull(3) ? null : reader.GetString(3),
                                reader.GetString(4),
                                reader.GetDateTime(5)
                            );

                            transaction.Category =
                                reader.IsDBNull(6) ? "Без категории" : reader.GetString(6);

                            return transaction;
                        }
                    }
                }
            }

            return null;
        }

        // Получение суммы по категориям
        public List<dynamic> GetCategoriesWithTotal(string type)
        {
            var list = new List<dynamic>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT c.id, c.category_name, COALESCE(SUM(t.amount), 0) as total
                    FROM aelina.categories c
                    LEFT JOIN aelina.transactions t ON c.id = t.category_id AND t.type = @type
                    WHERE c.type = @type
                    GROUP BY c.id, c.category_name";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                CategoryName = reader.GetString(1),
                                TotalAmount = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }

            return list;
        }

        // Получение расходов по дате
        public Dictionary<string, double> GetExpensesByDays()
        {
            var expenses = new Dictionary<string, double>();

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT DATE(transaction_date) AS expense_date, SUM(amount) AS total
            FROM aelina.transactions
            WHERE type = 'Расходы'
            GROUP BY DATE(transaction_date)
            ORDER BY DATE(transaction_date);
        ";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateOnly dateOnly = reader.GetFieldValue<DateOnly>(0);
                        double total = reader.GetDouble(1);

                        expenses[dateOnly.ToString("dd.MM")] = total;
                    }
                }
            }

            return expenses;
        }
    }
}