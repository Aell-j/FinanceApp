using FinanceApp.Models;
using FinanceApp.Windows;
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

namespace FinanceApp
{
    /// <summary>
    /// Interaction logic for AddCategory.xaml
    /// </summary>
    public partial class AddCategory : Window 
    {
        private static string[] types = new string[] { "Расходы", "Доходы" };
        private static Data db = new Data();
        public AddCategory()
        {
            InitializeComponent();
            LoadTypes();
        }

        private void LoadTypes()
        {
            cmb_category.ItemsSource = types;
            cmb_category.SelectedIndex = 0;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nameCategory = txt_name_category.Text;
            if(string.IsNullOrEmpty(nameCategory))
            {
                MessageBox.Show("Введите название категории!");
                return;
            }

            string description = txt_description.Text;

            if (cmb_category.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип категории!");
                return;
            }

            string selectedType = cmb_category.SelectedItem.ToString();
            Category category = new Category(0,nameCategory,selectedType);

            bool success = db.AddCategory(category);
            if (success)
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

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
