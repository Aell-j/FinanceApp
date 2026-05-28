using FinanceApp.Models;
using FinanceApp.Windows;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Transaction = FinanceApp.Models.Transaction;

namespace FinanceApp
{
    public partial class AddItem : Window
    {
        private static Data db = new Data();
        private int currentTransactionId = 0;
        private string currentType = "Расходы";

        public AddItem()
        {
            InitializeComponent();
            LoadData(currentType);
            btn_additem.Visibility = Visibility.Visible;
            btn_edititem.Visibility = Visibility.Collapsed;
        }


        public AddItem(Transaction transaction)
        {
            InitializeComponent();
            currentTransactionId = transaction.Id;
            currentType = transaction.Type;
            LoadData(currentType);
            txt_amount.Text = transaction.Amount.ToString();
            txt_description.Text = transaction.Description.ToString();

            SelecteCategory(transaction.Categoryid);
            btn_additem.Visibility = Visibility.Visible;
            btn_edititem.Visibility = Visibility.Collapsed;

        }

        // Добавить Транзакцию
        private void Add_Click(object sender, RoutedEventArgs e)
        { 
            if(!ValidateFields()) {  return; }

            Category selected = (Category)cmb_category.SelectedItem;

            Transaction transaction = new Transaction(
                0,
                selected.Id,
                decimal.Parse(txt_amount.Text),
                txt_description.Text.Trim(),
                currentType,
                DateTime.Now
            );

            bool success = db.AddTransaction(transaction);

            if(success)
            {
                MessageBox.Show("Запись успешно добавлена!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении записи. Пожалуйста, повторите попытку.");
                return;
            }
        }

        // Редктировать транзакцию
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if(!ValidateFields()) { return; }
            Category selected = (Category)cmb_category.SelectedItem;
            decimal amount = decimal.Parse(txt_amount.Text);
            string description = txt_description.Text;

            Transaction transaction = new Transaction(
                currentTransactionId,
                selected.Id,
                amount,
                description,
                selected.Type,
                DateTime.Now
            );

            bool success = db.EditTransaction(transaction);
            if (success)
            {
                MessageBox.Show("Запись успешно изменена!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при изменении записи. Пожалуйста, повторите попытку.");
                return;
            }
        }

        // Проверка полей
        private bool ValidateFields()
        {
            string description = txt_description.Text;
            if (string.IsNullOrWhiteSpace(txt_description.Text))
            {
                txt_description.Text = "Без наименования";
            }
            if (!decimal.TryParse(txt_amount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное значение числа(не строка и не отрицательное число)");
                return false;
            }
            if (cmb_category.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите категорию");
                return false;
            }
            return true;
        }

        private void LoadData(string type)
        {
            currentType = type;
            var categories = db.GetCategoriesByType(currentType);
            cmb_category.ItemsSource = categories;
            cmb_category.DisplayMemberPath = "CategoryName";
            cmb_category.SelectedIndex = 0;
        }

        private void SelecteCategory(int CategoryId)
        {
            var items = cmb_category.ItemsSource as System.Collections.IEnumerable;
            if (items == null) { return; }

            int index = 0;
            foreach ( Category item in items)
            {
                if (item.Id == CategoryId)
                {
                    cmb_category.SelectedIndex = index;
                    break;
                }
                index++;
            }

        }

        // Кнопка расходы
        private void btn_expense_Click(object sender, RoutedEventArgs e)
        {
            LoadData("Расходы");
            btn_expense.Style = (Style)FindResource("ActiveButton");
            btn_income.Style = (Style)FindResource("NotActiveButton");
        }

        // Кнопка доходы
        private void btn_income_Click(object sender, RoutedEventArgs e)
        {
            LoadData("Доходы");
            btn_expense.Style = (Style)FindResource("NotActiveButton");
            btn_income.Style = (Style)FindResource("ActiveButton");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
