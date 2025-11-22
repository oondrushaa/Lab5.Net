using Lab4.Net;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ElectronicsWPF
{
    public partial class MainWindow : Window
    {
        private readonly List<Electronics> devices = new List<Electronics>();

        public MainWindow()
        {
            InitializeComponent();
            DeviceTypeComboBox.SelectedIndex = 0;
        }

        private void DeviceTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string type = (DeviceTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            ExtraTextBox.Clear();

            if (type == "Phone")
                ExtraLabel.Content = "Пам'ять (ГБ):";
            else if (type == "Laptop")
                ExtraLabel.Content = "Розмір екрану:";
            else if (type == "SmartWatch")
                ExtraLabel.Content = "Час роботи (год):";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string brand = BrandTextBox.Text.Trim();
                double price = Convert.ToDouble(PriceTextBox.Text);
                int year = Convert.ToInt32(YearTextBox.Text);
                string type = (DeviceTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                Electronics device = null;

                if (type == "Phone")
                    device = new Phone(brand, price, year, Convert.ToInt32(ExtraTextBox.Text));

                if (type == "Laptop")
                    device = new Laptop(brand, price, year, Convert.ToDouble(ExtraTextBox.Text));

                if (type == "SmartWatch")
                    device = new SmartWatch(brand, price, year, Convert.ToInt32(ExtraTextBox.Text));

                devices.Add(device);
                RefreshList();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RefreshList()
        {
            DevicesListBox.ItemsSource = null;
            DevicesListBox.ItemsSource = devices;
        }

        private void ClearInputs()
        {
            BrandTextBox.Clear();
            PriceTextBox.Clear();
            YearTextBox.Clear();
            ExtraTextBox.Clear();
        }

        private void DevicesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DevicesListBox.SelectedItem is Electronics d)
            {
                string text = $"Тип: {d.GetType().Name}\n" +
                              $"Бренд: {d.Brand}\n" +
                              $"Ціна: {d.Price}\n" +
                              $"Рік: {d.Year}\n" +
                              $"Амортизація: {d.CalculateDepreciation():F2}\n";

                if (d is IDeviceStatus st) // Поліморфізм через використання інтерфейсу 
                    text += "\nСтан: " + st.GetStatus();

                if (d is IDeviceFeatures ft) // Поліморфізм через використання інтерфейсу 
                    text += "\nХарактеристики: " + ft.GetSpecialFeature();

                DetailsTextBox.Text = text;
            }
        }


        private void CalculateDepreciationButton_Click(object sender, RoutedEventArgs e)
        {
            double total = 0;

            foreach (var d in devices)
                total += d.CalculateDepreciation();

            TotalDepreciationTextBox.Text = total.ToString("F2");
        }

        private void CheckMaintenanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesListBox.SelectedItem is IMaintenanceService m)
                DetailsTextBox.Text += "\n\n" + m.GetMaintenanceInfo();
            else
                MessageBox.Show("Оберіть пристрій.");
        }
    }
}
