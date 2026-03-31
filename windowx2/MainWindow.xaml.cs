using System;
using System.Windows;
using windowx2;

namespace windowx2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя клиента!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderWindow orderWindow = new OrderWindow(name);
            bool? result = orderWindow.ShowDialog();

            if (result == true)
            {
                ResultTextBox.Text = $"✅ Заказ оформлен!\n\n" +
                                    $"👤 Клиент: {name}\n" +
                                    $"💰 Сумма заказа: {orderWindow.TotalAmount} ₽\n" +
                                    $"📅 Время заказа: {DateTime.Now:dd.MM.yyyy HH:mm}\n\n" +
                                    $"Спасибо за заказ! Ждём вас снова! 🍽️";
            }
            else
            {
                ResultTextBox.Text = $"❌ Заказ отменён.\n\n" +
                                    $"👤 Клиент: {name}\n" +
                                    $"📅 Время: {DateTime.Now:dd.MM.yyyy HH:mm}";
            }
        }
    }
}