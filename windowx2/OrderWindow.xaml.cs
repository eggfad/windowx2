using System;
using System.Collections.Generic;
using System.Windows;
using windowx2;

namespace windowx2
{
    public partial class OrderWindow : Window
    {
        public int TotalAmount { get; private set; } = 0;
        private string customerName;
        private Dictionary<string, int> selectedItems = new Dictionary<string, int>();

        public OrderWindow(string name)
        {
            InitializeComponent();
            customerName = name;
            WelcomeText.Text = $"👋 Здравствуйте, {name}!";

            // Подписываемся на события
            BurgerCheck.Checked += UpdateTotal;
            BurgerCheck.Unchecked += UpdateTotal;
            PizzaCheck.Checked += UpdateTotal;
            PizzaCheck.Unchecked += UpdateTotal;
            SaladCheck.Checked += UpdateTotal;
            SaladCheck.Unchecked += UpdateTotal;
            CoffeeCheck.Checked += UpdateTotal;
            CoffeeCheck.Unchecked += UpdateTotal;
            CakeCheck.Checked += UpdateTotal;
            CakeCheck.Unchecked += UpdateTotal;
        }

        private void UpdateTotal(object sender, RoutedEventArgs e)
        {
            int total = 0;
            selectedItems.Clear();

            if (BurgerCheck.IsChecked == true)
            {
                total += 150;
                selectedItems["🍔 Гамбургер"] = 150;
            }
            if (PizzaCheck.IsChecked == true)
            {
                total += 350;
                selectedItems["🍕 Пепперони"] = 350;
            }
            if (SaladCheck.IsChecked == true)
            {
                total += 200;
                selectedItems["🥗 Цезарь"] = 200;
            }
            if (CoffeeCheck.IsChecked == true)
            {
                total += 120;
                selectedItems["☕ Капучино"] = 120;
            }
            if (CakeCheck.IsChecked == true)
            {
                total += 180;
                selectedItems["🍰 Чизкейк"] = 180;
            }

            TotalAmount = total;
            TotalText.Text = $"{total} ₽";
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно блюдо!",
                              "Предупреждение",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Нет выбранных блюд!",
                              "Информация",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                return;
            }

            string details = $"👤 Клиент: {customerName}\n\n";
            details += "📋 Состав заказа:\n";
            details += "──────────────────────────────\n\n";

            foreach (var item in selectedItems)
            {
                details += $"  {item.Key}\n";
                details += $"     💰 {item.Value} ₽\n\n";
            }

            details += "──────────────────────────────\n";
            details += $"💰 ИТОГО: {TotalAmount} ₽";

            DetailsWindow detailsWindow = new DetailsWindow(details);
            detailsWindow.Owner = this;
            detailsWindow.Show();
        }
    }
}