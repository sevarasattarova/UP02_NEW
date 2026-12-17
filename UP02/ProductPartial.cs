using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP02
{
    public partial class Product
    {
        public bool IsHighDiscount => Discount > 17;

        public ImageSource ImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImageUrl))
                {
                    string localPath = Path.Combine(Environment.CurrentDirectory, "images", ImageUrl);
                    if (File.Exists(localPath))
                    {
                        try
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(localPath, UriKind.Absolute);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            return bitmap;
                        }
                        catch { }
                    }

                    string resourcePath = $"pack://application:,,,/images/{ImageUrl}";
                    try
                    {
                        return new BitmapImage(new Uri(resourcePath, UriKind.Absolute));
                    }
                    catch { }
                }

                return new BitmapImage(new Uri("pack://application:,,,/images/picture.png", UriKind.Absolute));
            }
        }

        public decimal FinalPrice
        {
            get
            {
                decimal safeDiscount = Math.Max(0, Math.Min(100, Discount));
                return Price - (Price * safeDiscount / 100m);
            }
        }
    }
}