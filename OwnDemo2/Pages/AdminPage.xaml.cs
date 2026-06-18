using OwnDemo2.DataBase;
using OwnDemo2.Dialogs;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.InteropServices;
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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;

        public AdminPage()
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
                allProducts=products;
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
                var orders = ConnectionDb.db.Order.Include(x => x.User).Include(x=>x.PickUpPoint).Include(x=>x.OrderStatus).ToList();
                OrdersList.ItemsSource = orders;    
            }
            catch
            {
                MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditProduct();
            if (addWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                try
                {
                    var orders = ConnectionDb.db.ProductOrder.Where(x => x.productId == product.id).ToList();
                    if (orders.Any())
                    {
                        MessageBox.Show("нельзя удалить есть в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                        return;
                    }
                    var res = MessageBox.Show("Точно хотите удалить?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (res == MessageBoxResult.Yes)
                    {
                        var productToDelete = ConnectionDb.db.Product.Find(product.id);
                        if (product != null)
                        {
                            ConnectionDb.db.Product.Remove(product);
                            ConnectionDb.db.SaveChanges();
                            MessageBox.Show("Удалено успешно", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProducts();
                        }
                    }
                    
                }
                catch
                {
                    MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(sender is Border border && border.Tag is Product product)
            {
                var editWindow = new AddEditProduct(product);
                if (editWindow.ShowDialog() == true)
                {
                   
                    LoadProducts();
                }
            }
        }
        private void ApplyFilters()
        {
            var filtered = new List<Product>(allProducts);
            var search = SearchText.Text.ToLower();
            filtered = filtered.Where(
               x=>x.name.ToLower().Contains(search)|| 
               x.article.ToLower().Contains(search)||
               x.description.ToLower().Contains(search)||
               x.Manufacturer.name.ToLower().Contains(search) ||
               x.Supplier.name.ToLower().Contains(search) ||
               x.Unit.name.ToLower().Contains(search) ||
               x.ProductCategory.name.ToLower().Contains(search)).ToList();

            var filter = FilterCombo.SelectedIndex;
            switch (filter)
            {
                case 1: filtered = filtered.Where(x=>x.discount>0&& x.discount<11.99).ToList(); break;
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
            if (allProducts != null) {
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

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditOrder();
            if (addWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }


        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                try
                {
                   
                    var res = MessageBox.Show("Точно хотите удалить?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (res == MessageBoxResult.Yes)
                    {
                        var orderToDelete = ConnectionDb.db.Order.Find(order.id);
                        if (orderToDelete != null)
                        {
                            ConnectionDb.db.Order.Remove(orderToDelete);
                            ConnectionDb.db.SaveChanges();
                            MessageBox.Show("Удалено успешно", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadOrders();
                        }
                    }

                }
                catch
                {
                    MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
        }

        private void Border_MouseLeftButtonDown_1(object sender, MouseButtonEventArgs e)
        {
            if(sender is Border border && border.Tag is Order order)
            {
                var editWindow = new AddEditOrder(order);
                if (editWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
        }
    }
}
