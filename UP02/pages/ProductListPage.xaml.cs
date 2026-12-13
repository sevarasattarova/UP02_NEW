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
using UP02;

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

                    var suppliers = App.Context.Supplier.ToList();
                    suppliers.Insert(0, new Supplier { Id = -1, Name = "Все поставщики" });
                    FilterCombo.ItemsSource = suppliers;
                    FilterCombo.DisplayMemberPath = "Name";
                    FilterCombo.SelectedIndex = 0;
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

        /// <summary>
        /// Загружает список актуальных (неудаленных) товаров из базы данных.
        /// </summary>
        private void LoadData()
        {
            _allProducts = App.Context.Product.Where(p => p.idDeleted == false).ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (FilterCombo == null || SearchBox == null || SortCombo == null || _allProducts == null)
                return;

            var query = _allProducts.AsEnumerable();

            if (FilterCombo.SelectedItem is Supplier selectedSupplier && selectedSupplier.Id != -1)
            {
                query = query.Where(p => p.SupplierId == selectedSupplier.Id);
            }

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
                case 1: query = query.OrderBy(p => p.Amount); break;
                case 2: query = query.OrderByDescending(p => p.Amount); break;
                case 3: query = query.OrderBy(p => p.Price); break;
                case 4: query = query.OrderByDescending(p => p.Price); break;
            }

            ProductsList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
        private void OrdersButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrderListPage(_currentUser));
        private void AddButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProductEditPage(null, _currentUser));

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser == null || _currentUser.RoleId != 1) return;
            var selectedProduct = ProductsList.SelectedItem as Product;
            if (selectedProduct != null)
            {
                NavigationService.Navigate(new ProductEditPage(selectedProduct, _currentUser));
            }
        }
    }
}