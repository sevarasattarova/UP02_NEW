using Microsoft.Win32;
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
                AmountBox.Text = _product.InStock.ToString();
                DiscountBox.Text = _product.Discount.ToString();
                ProductImage.Source = _product.ImagePath;
                _newImagePath = _product.Image;
            }
            else
            {
                _product = new Product();
                ProductImage.Source = _product.ImagePath;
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

                _newImagePath = Guid.NewGuid().ToString() + Path.GetExtension(dialog.FileName);
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }
                string destPath = Path.Combine(imagesDir, _newImagePath);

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

                BitmapImage displayImg = new BitmapImage();
                displayImg.BeginInit();
                displayImg.UriSource = new Uri(destPath);
                displayImg.CacheOption = BitmapCacheOption.OnLoad;
                displayImg.EndInit();
                ProductImage.Source = displayImg;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || CategoryCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля (Наименование, Категория)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Некорректная цена. Значение должно быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(AmountBox.Text, out int instock) || instock < 0)
            {
                MessageBox.Show("Некорректное количество. Значение должно быть неотрицательным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(DiscountBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Некорректная скидка. Значение должно быть целым числом от 0 до 100", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Защита от NullReferenceException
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

            _product.Name = NameBox.Text;
            _product.Description = DescriptionBox.Text;
            _product.CategoryId = (int)CategoryCombo.SelectedValue;
            _product.ManufacturerId = (int)ManufacturerCombo.SelectedValue;
            _product.SupplierId = (int)SupplierCombo.SelectedValue;
            _product.Price = price;
            _product.MeasurementUnit = UnitBox.Text;
            _product.InStock = instock;
            _product.Discount = discount;

            if (_product.Id == 0)
            {
                _product.Article = "ART" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
                _product.IsDeleted = false;
                _product.Image = _newImagePath;
                App.Context.Product.Add(_product);
            }
            else
            {
                // Если пользователь выбрал новое фото
                if (!string.IsNullOrWhiteSpace(_newImagePath) && _newImagePath != _product.Image)
                {
                    // Удаляем старое, если было
                    if (!string.IsNullOrWhiteSpace(_product.Image))
                    {
                        string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                        string oldPath = Path.Combine(imagesDir, _product.Image);
                        if (File.Exists(oldPath))
                        {
                            try { File.Delete(oldPath); } catch { }
                        }
                    }
                    _product.Image = _newImagePath;
                }
                // Если _newImagePath пуст или совпадает — оставляем старое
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
                    string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                    string path = Path.Combine(imagesDir, _product.Image);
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