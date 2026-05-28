using FinanceApp.Models;
using FinanceApp.Windows;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Transaction = FinanceApp.Models.Transaction;

namespace FinanceApp
{
    public partial class MainWindow : Window
    {
        private static Data db = new Data();
        private ObservableCollection<Transaction> transactions;
        public string[] FinanceLabels { get; set; }
        private string currentSort = "date";
        private bool isDescending = true;

        public MainWindow(string login, string email)
        {
            InitializeComponent();
            UserInitials.Text = login.Length > 0 ? login[0].ToString().ToUpper() : "U";
            UserNameText.Text = login;
            UserEmailText.Text = email;

            LoadData();
            MouseLeftButtonDown += (s, e) => DragMove();
        }

        private void LoadData()
        {
            decimal expence = db.GetTotalByType("Расходы");
            decimal income = db.GetTotalByType("Доходы");

            ExpensesText.Text = $"{expence:N0} ₽";
            IncomeText.Text = $"{income:N0} ₽";
            DashboardBalanceText.Text = $"{(income - expence):N0} ₽";

            var transactions = db.GetAllTransactions();

            DashboardTransactionListView.ItemsSource = transactions.Take(3).ToList();
            AllTransactionListView.ItemsSource = transactions;
            ExpenseCategoriesListBox.ItemsSource = db.GetCategoriesByType("Расходы");
            ExpenseCategoriesListBox.DisplayMemberPath = "CategoryName";
            IncomeCategoriesListBox.ItemsSource = db.GetCategoriesByType("Доходы");
            IncomeCategoriesListBox.DisplayMemberPath = "CategoryName";

            UpdateExpenseChart();
            UpdateFinanceChart();

        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            DashboardPage.Visibility = Visibility.Visible;
            TransactionsPage.Visibility = Visibility.Collapsed;
            CategoriesPage.Visibility = Visibility.Collapsed;
            PageTitleText.Text = "Статистика";
            UpdateNavigationButtons(DashboardButton);
        }

        private void TransactionsButton_Click(object sender, RoutedEventArgs e)
        {
            DashboardPage.Visibility = Visibility.Collapsed;
            TransactionsPage.Visibility = Visibility.Visible;
            CategoriesPage.Visibility = Visibility.Collapsed;
            PageTitleText.Text = "Транзакции";
            UpdateNavigationButtons(TransactionsButton);
        }
        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            DashboardPage.Visibility = Visibility.Collapsed;
            TransactionsPage.Visibility = Visibility.Collapsed;
            CategoriesPage.Visibility = Visibility.Visible;
            PageTitleText.Text = "Категории";
            UpdateNavigationButtons(CategoriesButton);
        }

        private void UpdateNavigationButtons(Button activeButton)
        {

            DashboardButton.Style = (Style)FindResource("NotActiveButtonStyle");
            TransactionsButton.Style = (Style)FindResource("NotActiveButtonStyle");
            CategoriesButton.Style = (Style)FindResource("NotActiveButtonStyle");

            if (activeButton == DashboardButton)
                DashboardButton.Style = (Style)FindResource("ActiveButtonStyle");
            else if (activeButton == TransactionsButton)
                TransactionsButton.Style = (Style)FindResource("ActiveButtonStyle");
            else if (activeButton == CategoriesButton)
                CategoriesButton.Style = (Style)FindResource("ActiveButtonStyle");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddItem window = new AddItem();
            window.Owner = this;
            window.Closed += (s, args) => LoadData();
            window.btn_edititem.Visibility = Visibility.Collapsed;
            window.EditItemTitle.Visibility = Visibility.Collapsed;
            window.btn_additem.Visibility = Visibility.Visible;
            window.AddItemTitle.Visibility = Visibility.Visible;

            window.Show();
        }

        private void Button_Edit_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var transactionId = (int)button.Tag;

            var transaction = db.GetTransactionById(transactionId);

            if (transaction != null)
            {
                AddItem window = new AddItem(transaction);
                window.Owner = this;
                window.Closed += (s, args) => LoadData();
                window.btn_edititem.Visibility = Visibility.Visible;
                window.EditItemTitle.Visibility = Visibility.Visible;
                window.btn_additem.Visibility = Visibility.Collapsed;
                window.AddItemTitle.Visibility = Visibility.Collapsed;
                window.Show();
            }
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var transactionId = (int)button.Tag;

            if (MessageBox.Show("Удалить транзакцию?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                db.DeleteTransaction(transactionId);
                LoadData();
            }
        }



        private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeWindow_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
                WindowState = WindowState.Normal;
            else
                WindowState = WindowState.Maximized;
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AddCategory(string type, TextBox textBox)
        {
            string name = textBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название категории");
                return;
            }

            Category category = new Category(0, name, type);
            db.AddCategory(category);

            textBox.Clear();
            LoadCategory();
        }

        private void DeleteCategoryExpense_Click(object sender, RoutedEventArgs e)
        {
            DeleteCategory(ExpenseCategoriesListBox, "Расходы");
        }

        private void DeleteCategoryIncome_Click(object sender, RoutedEventArgs e)
        {
            DeleteCategory(IncomeCategoriesListBox, "Доходы");
        }

        private void DeleteCategory(ListBox listBox, string type)
        {
            if (listBox.SelectedItem == null)
            {
                MessageBox.Show($"Выберите категорию {type} для удаления");
                return;
            }

            Category selected = (Category)listBox.SelectedItem;

            if (MessageBox.Show($"Удалить \"{selected.CategoryName}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                if (db.DeleteCategory(selected.Id))
                {
                    LoadCategory();
                }
            }
        }
        private void LoadCategory()
        {
            ExpenseCategoriesListBox.ItemsSource = db.GetCategoriesByType("Расходы");
            ExpenseCategoriesListBox.DisplayMemberPath = "CategoryName";

            IncomeCategoriesListBox.ItemsSource = db.GetCategoriesByType("Доходы");
            IncomeCategoriesListBox.DisplayMemberPath = "CategoryName";
        }

        private void AddCategoryExpense_Click(object sender, RoutedEventArgs e)
        {
            AddCategory("Расходы", NewExpenseCategoryTextBox);
        }

        private void AddCategoryIncome_Click(object sender, RoutedEventArgs e)
        {
            AddCategory("Доходы", NewIncomeCategoryTextBox);
        }


        // Диаграмма бублик
        private void UpdateExpenseChart()
        {
            if (ExpenseChart == null)
                return;

            ExpenseChart.Series = new SeriesCollection();

            var expenses = db.GetCategoriesWithTotal("Расходы");

            var colors = new[]
            {
        "#B6FF56",
        "#84CC16",
        "#65A30D",
        "#4D7C0F",
        "#A3E635"
    };

            int i = 0;
            decimal total = 0;

            foreach (var cat in expenses)
            {
                if (cat.TotalAmount > 0)
                {
                    total += cat.TotalAmount;

                    ExpenseChart.Series.Add(new PieSeries
                    {
                        Title = cat.CategoryName,

                        Values = new ChartValues<decimal>
                {
                    cat.TotalAmount
                },

                        DataLabels = false,

                        StrokeThickness = 0,

                        Fill = (Brush)new BrushConverter()
                            .ConvertFromString(colors[i % colors.Length])
                    });

                    i++;
                }
            }

            TotalExpenseText.Text = $"{total:N0} ₽";
        }

        // Диаграмма Столбчатые графики расходов по датам
        private void UpdateFinanceChart()
        {
            ExpensesBarChart.Series.Clear();

            var dailyExpenses = db.GetExpensesByDays();

            var values = new ChartValues<double>();

            List<string> labels = new List<string>();

            foreach (var item in dailyExpenses)
            {
                labels.Add(item.Key);

                values.Add(item.Value);
            }

            if (values.Count == 0)
            {
                labels.Add("Нет данных");
                values.Add(0);
            }

            ExpensesBarChart.Series = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Расходы по дням",
            Values = values,
            Fill = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#B6FF56")),
            DataLabels = true,
            MaxColumnWidth = 40,
            Foreground = new SolidColorBrush(Colors.White)
        }
    };

            if (ExpensesBarChart.AxisX != null && ExpensesBarChart.AxisX.Count > 0)
            {
                ExpensesBarChart.AxisX[0].Labels = labels;
            }
        }

        private void UpdateSortIndicators()
        {
            DateArrow.Visibility = Visibility.Collapsed;
            AmountArrow.Visibility = Visibility.Collapsed;
            CategoryArrow.Visibility = Visibility.Collapsed;
            TypeArrow.Visibility = Visibility.Collapsed;

            string arrow = isDescending ? " ↓" : " ↑";

            switch (currentSort)
            {
                case "date":
                    DateArrow.Visibility = Visibility.Visible;
                    DateArrow.Text = arrow;
                    break;
                case "amount":
                    AmountArrow.Visibility = Visibility.Visible;
                    AmountArrow.Text = arrow;
                    break;
                case "category":
                    CategoryArrow.Visibility = Visibility.Visible;
                    CategoryArrow.Text = arrow;
                    break;
                case "type":
                    TypeArrow.Visibility = Visibility.Visible;
                    TypeArrow.Text = arrow;
                    break;
            }
        }

        private void SortByDate_Click(object sender, RoutedEventArgs e)
        {
            if (currentSort == "date")
                isDescending = !isDescending;
            else
            {
                currentSort = "date";
                isDescending = true;
            }

            string order = isDescending ? "desc" : "asc";
            AllTransactionListView.ItemsSource = db.GetAllTransactions("date", order);
            UpdateSortIndicators();
        }

        private void SortByAmount_Click(object sender, RoutedEventArgs e)
        {
            if (currentSort == "amount")
                isDescending = !isDescending;
            else
            {
                currentSort = "amount";
                isDescending = true;
            }

            string order = isDescending ? "desc" : "asc";
            AllTransactionListView.ItemsSource = db.GetAllTransactions("amount", order);
            UpdateSortIndicators();
        }

        private void SortByCategory_Click(object sender, RoutedEventArgs e)
        {
            if (currentSort == "category")
                isDescending = !isDescending;
            else
            {
                currentSort = "category";
                isDescending = true;
            }

            string order = isDescending ? "desc" : "asc";
            AllTransactionListView.ItemsSource = db.GetAllTransactions("category", order);
            UpdateSortIndicators();
        }

        private void SortByType_Click(object sender, RoutedEventArgs e)
        {
            if (currentSort == "type")
                isDescending = !isDescending;
            else
            {
                currentSort = "type";
                isDescending = true;
            }

            string order = isDescending ? "desc" : "asc";
            AllTransactionListView.ItemsSource = db.GetAllTransactions("type", order);
            UpdateSortIndicators();
        }
    }
}