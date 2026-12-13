using UP02;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP02.pages
{
    /// <summary>
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        private User _currentUser;
        private List<Product> _allProducts;

        public ProductListPage(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (user != null)
            {
                UserNameText.Text = user.FullName;
                if (user.RoleId == 1 || user.RoleId == 2)
                {
                    FilterPanel.Visibility = Visibility.Visible;
                    OrdersButton.Visibility = Visibility.Visible;
                }
                if (user.RoleId == 1)
                {
                    AddButton.Visibility = Visibility.Visible;
                }
            }
            else
            {
                UserNameText.Text = "Гость";
            }

            Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            _allProducts = App.Context.Product.Where(p => p.IsDeleted == false).ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (FilterCombo == null || SearchBox == null || SortCombo == null || _allProducts == null)
                return;

            var query = _allProducts.AsEnumerable();

            if (FilterCombo.SelectedIndex == 1)
                query = query.Where(p => p.Discount >= 0 && p.Discount < 12);
            else if (FilterCombo.SelectedIndex == 2)
                query = query.Where(p => p.Discount >= 12 && p.Discount < 19);
            else if (FilterCombo.SelectedIndex == 3)
                query = query.Where(p => p.Discount >= 19);

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                query = query.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) ||
                    (p.Category != null && p.Category.Name.ToLower().Contains(search)) ||
                    (p.Manufacturer != null && p.Manufacturer.Name.ToLower().Contains(search)) ||
                    (p.Supplier != null && p.Supplier.Name.ToLower().Contains(search))
                );
            }

            switch (SortCombo.SelectedIndex)
            {
                case 1: query = query.OrderBy(p => p.InStock); break;
                case 2: query = query.OrderByDescending(p => p.InStock); break;
                case 3: query = query.OrderBy(p => p.Price); break;
                case 4: query = query.OrderByDescending(p => p.Price); break;
                case 5: query = query.OrderBy(p => p.Discount); break;
                case 6: query = query.OrderByDescending(p => p.Discount); break;
            }

            ProductsList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
        private void OrdersButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrderListPage(_currentUser));
        private void AddButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProductEditPage(null, _currentUser));

        private void ProductsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_currentUser == null || _currentUser.RoleId != 1)
            {
                return;
            }

            var selectedProduct = ProductsList.SelectedItem as Product;

            if (selectedProduct != null)
            {
                NavigationService.Navigate(new ProductEditPage(selectedProduct, _currentUser));
            }
        }
    }
}