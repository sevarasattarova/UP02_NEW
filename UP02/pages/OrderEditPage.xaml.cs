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
    /// Логика взаимодействия для OrderEditPage.xaml
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private Order _order;
        private User _currentUser;

        public OrderEditPage(Order order, User user)
        {
            InitializeComponent();
            _currentUser = user;

            StatusCombo.ItemsSource = App.Context.Status.ToList();
            AddressCombo.ItemsSource = App.Context.PickUpPoint.ToList();

            if (order != null)
            {
                _order = order;
                ArticleBox.Text = _order.Article;
                StatusCombo.SelectedValue = _order.StatusId;
                AddressCombo.SelectedValue = _order.PickUpPointId;
                OrderDatePicker.SelectedDate = _order.OrderDate;
                DeliveryDatePicker.SelectedDate = _order.ReceivingDate;
            }
            else
            {
                _order = new Order();
            }
        }

        /// <summary>
        /// Сохраняет данные заказа в базу данных. Выполняет валидацию введенных значений.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleBox.Text) || StatusCombo.SelectedItem == null || AddressCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _order.Article = ArticleBox.Text;
            _order.StatusId = (int)StatusCombo.SelectedValue;
            _order.PickUpPointId = (int)AddressCombo.SelectedValue;
            _order.OrderDate = OrderDatePicker.SelectedDate;
            _order.ReceivingDate = DeliveryDatePicker.SelectedDate;

            if (_order.Id == 0)
            {
                _order.UserId = _currentUser.Id;
                _order.Code = new Random().Next(100, 999);
                _order.isDeleted = false;
                App.Context.Order.Add(_order);
            }

            App.Context.SaveChanges();
            NavigationService.GoBack();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_order.Id == 0) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _order.isDeleted = true;
                App.Context.SaveChanges();
                NavigationService.GoBack();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}