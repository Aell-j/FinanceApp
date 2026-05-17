using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using FinanceApp.Models;
using MaterialDesignThemes.Wpf;
using FinanceApp.Windows;

namespace FinanceApp
{
    public partial class AddItem : Window
    {
        private static Data db = new Data();
        public AddItem()
        {
            InitializeComponent();
            LoadData("Доходы");

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string description = txt_description.Text;
            if(!decimal.TryParse(txt_amount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректное значение числа(не строка и не отрицательное число)");
                return;
            }
            if(cmb_category.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите категорию");
                return;
            }
            Category selected = (Category)cmb_category.SelectedItem;
            string categoryName = selected.CategoryName;
            string type = selected.Type;

            Transaction transaction = new Transaction(0, selected.Id, amount, description, type, DateTime.Now);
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


        private void LoadData(string type)
        {
            var categories = db.GetCategoriesByType(type);
            cmb_category.ItemsSource = categories;
            cmb_category.DisplayMemberPath = "CategoryName";
        }

        private void btn_expense_Click(object sender, RoutedEventArgs e)
        {
            LoadData("Расходы");
            btn_expense.Style = (Style)FindResource("ActiveButton");
            btn_income.Style = (Style)FindResource("NotActiveButton");
        }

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
