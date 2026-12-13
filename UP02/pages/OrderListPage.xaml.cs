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
    /// Логика взаимодействия для OrderListPage.xaml
    /// </summary>
    public partial class OrderListPage : Page
    {
        private User _currentUser;

        public OrderListPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserNameText.Text = user.FullName;

            if (user.RoleId == 1)
            {
                AddButton.Visibility = Visibility.Visible;
            }

            Loaded += (s, e) => LoadData();
        }

        /// <summary>
        /// Загружает список актуальных (неудаленных) заказов из базы данных.
        /// </summary>
        private void LoadData()
        {
            OrdersList.ItemsSource = App.Context.Order.Where(o => o.isDeleted == false).ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void AddButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrderEditPage(null, _currentUser));

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser.RoleId != 1) return;

            var selectedOrder = OrdersList.SelectedItem as Order;
            if (selectedOrder != null)
            {
                NavigationService.Navigate(new OrderEditPage(selectedOrder, _currentUser));
            }
        }
    }
}
