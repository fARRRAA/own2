using OwnDemo2.DataBase;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace OwnDemo2.Pages
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        private List<Product> allProducts;

        public ClientPage()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            try
            {
                var products = ConnectionDb.db.Product
                    .Include(x => x.Manufacturer).Include(x => x.Supplier).Include(x => x.Unit).Include(x => x.ProductCategory).ToList();
                allProducts = products;
                ProductsList.ItemsSource = products;
            }
            catch
            {
                MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
    }
}
