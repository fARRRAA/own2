using Microsoft.Win32;
using OwnDemo2.DataBase;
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
using System.Windows.Shapes;

namespace OwnDemo2.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Window
    {
        private Product editingProduct;
        private bool isEdit;
        private string selectedImage;
        private string originalImage;
        private bool imageDeleted = false;
        public AddEditProduct()
        {
            InitializeComponent();
            isEdit = false;
            DialogTitle.Text = "Add Product";
            LoadCombo();
        }
        public AddEditProduct(Product product)
        {
            InitializeComponent();
            isEdit = true;
            editingProduct = product;
            DialogTitle.Text = "edit Product";
            LoadProductData();
            LoadCombo();
        }
        private void LoadCombo()
        {
            try
            {
                var units = ConnectionDb.db.Unit.ToList();
                UnitCombo.ItemsSource = units;
                var manufs = ConnectionDb.db.Manufacturer.ToList();
                var supps = ConnectionDb.db.Supplier.ToList();
                SupplierCombo.ItemsSource = supps;
                ManufacterCombo.ItemsSource = manufs;
                var cats = ConnectionDb.db.ProductCategory.ToList();
                CategoryCombo.ItemsSource = cats;
            }
            catch
            {
                MessageBox.Show("ошибка получения данных попробуйте позже", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }
        private void LoadProductData()
        {
            if (editingProduct != null)
            {
                ArticleText.Text = editingProduct.article.ToString();
                NameText.Text = editingProduct.name;
                DescText.Text = editingProduct.description;
                PriceText.Text = editingProduct.price.ToString();
                DiscountText.Text = editingProduct.discount.ToString();
                InStockText.Text = editingProduct.inStock.ToString();
                UnitCombo.SelectedItem = editingProduct.Unit;
                ManufacterCombo.SelectedItem = editingProduct.Manufacturer;
                SupplierCombo.SelectedItem = editingProduct.Supplier;
                CategoryCombo.SelectedItem = editingProduct.ProductCategory;
                if (!string.IsNullOrEmpty(editingProduct.photo))
                {
                    originalImage = editingProduct.photo;
                    var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", editingProduct.photo);
                    if (File.Exists(path))
                    {
                        ImagePhoto.Source = new BitmapImage(new Uri(path));
                    }
                }


            }
        }
        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ArticleText.Text) ||
                string.IsNullOrEmpty(NameText.Text) ||
                string.IsNullOrEmpty(DescText.Text) ||
                 string.IsNullOrEmpty(PriceText.Text) ||
                 string.IsNullOrEmpty(DiscountText.Text) ||
                  string.IsNullOrEmpty(InStockText.Text) ||
                  UnitCombo.SelectedItem == null || CategoryCombo.SelectedItem == null ||
                  ManufacterCombo.SelectedItem == null || SupplierCombo.SelectedItem == null
                )
            {
                MessageBox.Show("заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;

            }
            if (!decimal.TryParse(PriceText.Text, out decimal price)|| price <= 0)
            {
                MessageBox.Show("цена должна быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;

            }
            if (!int.TryParse(DiscountText.Text, out int disc) || disc < 0 || disc > 100)
            {
                MessageBox.Show("скидка должна быть от 0 до 100%", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;

            }
            if (!int.TryParse(InStockText.Text, out int quantity) || quantity < 0)
               
            {
                MessageBox.Show("колв-во на складе должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return;
            }
            try
            {
                var product = isEdit ? editingProduct : new Product();
                product.article = ArticleText.Text;
                product.name = NameText.Text;
                product.description = DescText.Text;
                product.price = decimal.Parse(PriceText.Text);
                product.discount = int.Parse(DiscountText.Text);
                product.inStock = int.Parse(InStockText.Text);
                
                var unit = UnitCombo.SelectedItem as Unit;
                product.unitId = unit.id;
                var manuf = ManufacterCombo.SelectedItem as Manufacturer;
                product.manufacturerId = manuf.id;
                var supp = SupplierCombo.SelectedItem as Supplier;
                product.supplierId = supp.id;
                var cat = CategoryCombo.SelectedItem as ProductCategory;
                product.categoryId = cat.id;
                if (!string.IsNullOrEmpty(selectedImage))
                {
                    var fileName = SaveImage(selectedImage);
                    if (isEdit&& !string.IsNullOrEmpty(originalImage)&&originalImage!=fileName)
                    {
                        DeleteOldImage(originalImage);
                    }
                    product.photo = fileName;

                }
                else if (isEdit && imageDeleted)
                {
                    DeleteOldImage(originalImage);
                    product.photo = null;
                }
                if (!isEdit)
                {
                    ConnectionDb.db.Product.Add
                        (product);
                }
                ConnectionDb.db.SaveChanges();
                MessageBox.Show(isEdit ? "отредактировано успешно" : "Добавлено успешно", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch
            {
                MessageBox.Show("ошибка создания, повторите", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void DeleteOldImage(string path)
        {
            try
            {
                var file = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", originalImage);
                if (File.Exists(file)&& path!="picture.png")
                {
                    File.Delete(file);

                }
            }
            catch
            {

            }
            
        }
        private string SaveImage(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            var folder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if(!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            var fileName=System.IO.Path.GetFileName(path);
            if (File.Exists(System.IO.Path.Combine(folder, fileName)))
            {
                return fileName;
            }
            File.Copy(path,System.IO.Path.Combine(folder,fileName),true);
            return fileName;
        }
        private void AddPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;";
            if (dialog.ShowDialog() == true)
            {
                selectedImage = dialog.FileName;
                ImagePhoto.Source = new BitmapImage(new Uri(selectedImage));
            }
        }

        private void DeletePhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            selectedImage = null;
            ImagePhoto.Source = null;
            imageDeleted = true;

        }



        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
