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
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;

        public ManagerPage()
        {
            InitializeComponent();
            LoadProducts();
            LoadOrders();
        }
        private void LoadProducts()
        {
            try
            {
                var products = ConnectionDb.db.Product
                    .Include(x => x.Manufacturer).Include(x => x.Supplier).Include(x => x.Unit).Include(x => x.ProductCategory).ToList();
                allProducts = products;
                filteredProducts = allProducts;
                ProductsList.ItemsSource = products;
            }
            catch
            {
                MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void LoadOrders()
        {
            try
            {
                var orders = ConnectionDb.db.Order.Include(x => x.User).Include(x => x.PickUpPoint).Include(x => x.OrderStatus).ToList();
                OrdersList.ItemsSource = orders;
            }
            catch
            {
                MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void ApplyFilters()
        {
            var filtered = new List<Product>(allProducts);
            var search = SearchText.Text.ToLower();
            filtered = filtered.Where(
               x => x.name.ToLower().Contains(search) ||
               x.article.ToLower().Contains(search) ||
               x.description.ToLower().Contains(search) ||
               x.Manufacturer.name.ToLower().Contains(search) ||
               x.Supplier.name.ToLower().Contains(search) ||
               x.Unit.name.ToLower().Contains(search) ||
               x.ProductCategory.name.ToLower().Contains(search)).ToList();

            var filter = FilterCombo.SelectedIndex;
            switch (filter)
            {
                case 1: filtered = filtered.Where(x => x.discount > 0 && x.discount < 11.99).ToList(); break;
                case 2: filtered = filtered.Where(x => x.discount >= 12 && x.discount < 18.99).ToList(); break;
                case 3: filtered = filtered.Where(x => x.discount >= 19).ToList(); break;


            }
            var sort = SortCombo.SelectedIndex;
            switch (sort)
            {
                case 1: filtered = filtered.OrderByDescending(x => x.inStock).ToList(); break;
                case 2: filtered = filtered.OrderBy(x => x.inStock).ToList(); break;
                case 3: filtered = filtered.OrderByDescending(x => x.price).ToList(); break;
                case 4: filtered = filtered.OrderBy(x => x.price).ToList(); break;
                case 5: filtered = filtered.OrderByDescending(x => x.discount).ToList(); break;
                case 6: filtered = filtered.OrderBy(x => x.discount).ToList(); break;
            }
            ProductsList.ItemsSource = filtered;
        }
        private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }
    }
}
