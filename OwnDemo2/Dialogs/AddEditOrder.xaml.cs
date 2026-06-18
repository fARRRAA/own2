using OwnDemo2.DataBase;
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
using System.Windows.Shapes;

namespace OwnDemo2.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrder.xaml
    /// </summary>
    public partial class AddEditOrder : Window
    {
        private Order editingOrder;
        private bool isEdit;
        public AddEditOrder()
        {
            InitializeComponent();
            isEdit = false;
            LoadCombo();
        }
        public AddEditOrder(Order order)
        {
            InitializeComponent();
            editingOrder = order;
            isEdit = true;
            LoadCombo();
            LoadOrder();
        }
        private void LoadCombo()
        {
            try
            {
                var users = ConnectionDb.db.User.Where(x => x.roleId == 3).ToList();
                ClientCombo.ItemsSource = users;
                var pickups = ConnectionDb.db.PickUpPoint.ToList();
                PickUpCombo.ItemsSource = pickups;
                var statuses = ConnectionDb.db.OrderStatus.ToList();
                StatusCombo.ItemsSource = statuses;

            }
            catch
            {

            }
        }
        private void LoadOrder()
        {
            try
            {
                OrderNumberText.Text = editingOrder.orderNumber.ToString();
                OrderDateText.SelectedDate = editingOrder.orderDate;
                DeliveryDateText.SelectedDate = editingOrder.deliveryDate;
                PickUpCombo.SelectedItem = editingOrder.PickUpPoint;
                ClientCombo.SelectedItem = editingOrder.User;
                StatusCombo.SelectedItem = editingOrder.OrderStatus;
                CodeText.Text = editingOrder.code.ToString();

            }
            catch
            {

            }
        }
        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OrderNumberText.Text) ||
                string.IsNullOrEmpty(CodeText.Text) || !OrderDateText.SelectedDate.HasValue || !DeliveryDateText.SelectedDate.HasValue ||

                  ClientCombo.SelectedItem == null || StatusCombo.SelectedItem == null ||
                  PickUpCombo.SelectedItem == null

                  )
            {
                MessageBox.Show("заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

           try
            {
                var order = isEdit ? editingOrder : new Order();
                var number = Convert.ToInt32(OrderNumberText.Text);

                var check = ConnectionDb.db.Order.FirstOrDefault(x => x.orderNumber == number && (!isEdit || x.id != order.id));
                if (check != null) { MessageBox.Show("pridumayte drugoy ordernumber"); return; }
                ;
                order.orderNumber = number;
                order.orderDate = OrderDateText.SelectedDate.Value;
                order.deliveryDate = DeliveryDateText.SelectedDate.Value;
                order.code = Convert.ToInt32(CodeText.Text);
                var client = ClientCombo.SelectedItem as User;
                order.userId = client.id;
                var pickup = PickUpCombo.SelectedItem as PickUpPoint;
                order.pickUpPointId = pickup.id;
                var status = StatusCombo.SelectedItem as OrderStatus;
                order.statusId = status.id;
                if (!isEdit)
                {
                    ConnectionDb.db.Order.Add(order);
                }
                ConnectionDb.db.SaveChanges();
                DialogResult = true;
                MessageBox.Show(isEdit ? "отредактировано успешно" : "Добавлено успешно", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch
            {
                MessageBox.Show("ошибка создания, повторите", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
