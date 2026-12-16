using UP02;
using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Win32;

namespace UP02.pages
{
    /// <summary>
    /// Логика взаимодействия для ProductEditPage.xaml
    /// </summary>
    public partial class ProductEditPage : Page
    {
        private Product _product;
        private string _newImagePath;
        private static bool _isOpen = false;

        public ProductEditPage(Product product, User user)
        {
            InitializeComponent();

            if (_isOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService.GoBack();
                return;
            }
            _isOpen = true;
            Unloaded += (s, e) => _isOpen = false;

            CategoryCombo.ItemsSource = App.Context.Category.ToList();
            ManufacturerCombo.ItemsSource = App.Context.Manufacturer.ToList();
            SupplierCombo.ItemsSource = App.Context.Supplier.ToList();

            // Сбрасываем путь к новой картинке при каждом открытии
            _newImagePath = null;

            if (product != null)
            {
                _product = product;
                NameBox.Text = _product.Name;
                DescriptionBox.Text = _product.Description;
                CategoryCombo.SelectedValue = _product.CategoryId;
                ManufacturerCombo.SelectedValue = _product.ManufacturerId;
                SupplierCombo.SelectedValue = _product.SupplierId;
                PriceBox.Text = _product.Price.ToString();
                UnitBox.Text = _product.MeasurementUnit;
                StockBox.Text = _product.InStock.ToString();
                DiscountBox.Text = _product.Discount.ToString();

                LoadProductImage(_product.Image);
            }
            else
            {
                _product = new Product();
                ProductImage.Source = null;
            }
        }

        /// <summary>
        /// Загружает картинку товара: сначала с диска, потом из ресурсов, потом заглушку.
        /// </summary>
        private void LoadProductImage(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
            {
                ProductImage.Source = null;
                return;
            }

            // 1. Пробуем найти файл на диске в папке images
            string localPath = Path.Combine(Environment.CurrentDirectory, "images", imageName);
            if (File.Exists(localPath))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(localPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ProductImage.Source = bitmap;
                    return;
                }
                catch { /* пробуем дальше */ }
            }

            // 2. Пробуем найти встроенный ресурс
            string resourcePath = $"pack://application:,,,/images/{imageName}";
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(resourcePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                ProductImage.Source = bitmap;
                return;
            }
            catch { /* ресурс не найден */ }

            // 3. Заглушка (если есть в ресурсах)
            try
            {
                BitmapImage placeholder = new BitmapImage();
                placeholder.BeginInit();
                placeholder.UriSource = new Uri("pack://application:,,,/images/picture.png", UriKind.Absolute);
                placeholder.CacheOption = BitmapCacheOption.OnLoad;
                placeholder.EndInit();
                ProductImage.Source = placeholder;
            }
            catch
            {
                ProductImage.Source = null;
            }
        }

        private void LoadImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg";

            if (dialog.ShowDialog() == true)
            {
                BitmapImage originalImg = new BitmapImage();
                originalImg.BeginInit();
                originalImg.UriSource = new Uri(dialog.FileName);
                originalImg.CacheOption = BitmapCacheOption.OnLoad;
                originalImg.EndInit();

                _newImagePath = Path.GetFileName(dialog.FileName);
                string destPath = Path.Combine(Environment.CurrentDirectory, "images", _newImagePath);

                string directoryPath = Path.GetDirectoryName(destPath);
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                if (originalImg.PixelWidth > 300 || originalImg.PixelHeight > 200)
                {
                    double ratio = Math.Min(300.0 / originalImg.PixelWidth, 200.0 / originalImg.PixelHeight);
                    TransformedBitmap tb = new TransformedBitmap(originalImg, new ScaleTransform(ratio, ratio));

                    using (FileStream stream = new FileStream(destPath, FileMode.Create))
                    {
                        BitmapEncoder encoder;
                        if (Path.GetExtension(destPath).ToLower() == ".png")
                        {
                            encoder = new PngBitmapEncoder();
                        }
                        else
                        {
                            encoder = new JpegBitmapEncoder();
                        }

                        encoder.Frames.Add(BitmapFrame.Create(tb));
                        encoder.Save(stream);
                    }
                }
                else
                {
                    File.Copy(dialog.FileName, destPath, true);
                }

                // Отображаем новую картинку сразу (через тот же метод)
                LoadProductImage(_newImagePath);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || CategoryCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля (Наименование, Категория)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка на null для всех ComboBox перед приведением к int
            if (CategoryCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (ManufacturerCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (SupplierCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Некорректная цена. Значение должно быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Некорректное количество. Значение должно быть неотрицательным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(DiscountBox.Text, out int discount) || discount < 0)
            {
                MessageBox.Show("Некорректная скидка. Значение должно быть неотрицательным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _product.Name = NameBox.Text;
            _product.Description = DescriptionBox.Text;
            _product.CategoryId = (int)CategoryCombo.SelectedValue;
            _product.ManufacturerId = (int)ManufacturerCombo.SelectedValue;
            _product.SupplierId = (int)SupplierCombo.SelectedValue;
            _product.Price = price;
            _product.MeasurementUnit = UnitBox.Text;
            _product.InStock = stock;
            _product.Discount = discount;

            if (_product.Id == 0)
            {
                // Новый товар
                _product.Id = App.Context.Product.Any() ? App.Context.Product.Max(p => p.Id) + 1 : 1;
                _product.Article = "ART" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
                _product.IsDeleted = false;
                _product.Image = _newImagePath;
                App.Context.Product.Add(_product);
            }
            else
            {
                // Существующий товар: меняем картинку только если пользователь выбрал новую
                if (!string.IsNullOrWhiteSpace(_newImagePath) && _newImagePath != _product.Image)
                {
                    // Удаляем старую картинку с диска
                    if (!string.IsNullOrWhiteSpace(_product.Image))
                    {
                        string oldPath = Path.Combine(Environment.CurrentDirectory, "images", _product.Image);
                        if (File.Exists(oldPath))
                        {
                            try { File.Delete(oldPath); } catch { }
                        }
                    }

                    // Переименовываем новую картинку (чтобы избежать конфликтов имён)
                    string ext = Path.GetExtension(_newImagePath);
                    string newFileName = _product.Id.ToString() + "_" + Guid.NewGuid().ToString().Substring(0, 4) + ext;
                    string tempPath = Path.Combine(Environment.CurrentDirectory, "images", _newImagePath);
                    string newPath = Path.Combine(Environment.CurrentDirectory, "images", newFileName);

                    if (File.Exists(tempPath))
                    {
                        if (File.Exists(newPath)) File.Delete(newPath);
                        File.Move(tempPath, newPath);
                    }

                    _product.Image = newFileName;
                }
                // Если _newImagePath пуст — картинка не менялась, _product.Image остаётся прежним
            }

            App.Context.SaveChanges();
            NavigationService.GoBack();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_product.Id == 0) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(_product.Image))
                {
                    string path = Path.Combine(Environment.CurrentDirectory, "images", _product.Image);
                    if (File.Exists(path))
                    {
                        try { File.Delete(path); } catch { }
                    }
                }

                _product.IsDeleted = true;
                App.Context.SaveChanges();
                NavigationService.GoBack();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}