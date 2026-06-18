using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnDemo2.DataBase
{
    internal static  class CurrentUser
    {
        public static User user { get; set; }
    }
    public partial class Product
    {
        public bool hasDiscount => discount > 0;
        public bool highDiscount => discount > 15;
        public bool outOfStock => inStock <= 0;
        public decimal finalPrice =>(decimal)( price * (1 - discount / 100m));
        public string imagePath
        {
            get
            {
                if (!string.IsNullOrEmpty(photo))
                {
                    var photoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", photo);
                    if(File.Exists(photoPath))
                    {
                        return photoPath;
                    }

                }
                return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "picture.png");
            }
        }
    }
    public partial class PickUpPoint
    {
        public string FullAddress => $"{Street.City.name}, {Street.name}, {houseNumber}";
    }
}
