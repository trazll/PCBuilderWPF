using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PCBuilderWPF
{
    public class PCComponent
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public PCComponent(string type, string name, decimal price)
        {
            Type = type;
            Name = name;
            Price = price;
        }
    }

    public static class ComponentCatalog
    {
        public static readonly Dictionary<string, List<PCComponent>> Items = new()
        {
            ["CPU"] = new() {
                new("Процессор", "Intel Core i5-13400F", 18500m),
                new("Процессор", "AMD Ryzen 5 7600", 22000m),
                new("Процессор", "Intel Core i7-13700K", 39000m),
                new("Процессор", "AMD Ryzen 7 7700X", 35000m)
            },
            ["GPU"] = new() {
                new("Видеокарта", "NVIDIA RTX 4060 8GB", 36000m),
                new("Видеокарта", "NVIDIA RTX 4070 12GB", 55000m),
                new("Видеокарта", "AMD RX 7800 XT 16GB", 52000m)
            },
            ["RAM"] = new() {
                new("Опер. память", "16 ГБ DDR4 3200MHz", 20985m),
                new("Опер. память", "32 ГБ DDR4 3600MHz", 42000m),
                new("Опер. память", "32 ГБ DDR5 6000MHz", 91000m)
            },
            ["PSU"] = new() {
                new("Блок питания", "550W 80+ Bronze", 5500m),
                new("Блок питания", "750W 80+ Gold", 8500m),
                new("Блок питания", "850W 80+ Gold Modular", 11000m)
            },
            ["MB"] = new() {
                new("Мат. плата", "B760 (Intel)", 11000m),
                new("Мат. плата", "Z790 (Intel)", 22000m),
                new("Мат. плата", "B650 (AMD)", 14000m)
            },
            ["Storage"] = new() {
                new("Накопитель", "1 ТБ NVMe SSD", 6500m),
                new("Накопитель", "2 ТБ NVMe SSD", 12000m),
                new("Накопитель", "1 ТБ SSD + 2 ТБ HDD", 9500m)
            }
        };
    }

    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, PCComponent> selected = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadAllCombos();
        }

        private void LoadAllCombos()
        {
            CpuCombo.ItemsSource = ComponentCatalog.Items["CPU"];
            GpuCombo.ItemsSource = ComponentCatalog.Items["GPU"];
            RamCombo.ItemsSource = ComponentCatalog.Items["RAM"];
            PsuCombo.ItemsSource = ComponentCatalog.Items["PSU"];
            MbCombo.ItemsSource = ComponentCatalog.Items["MB"];
            StorageCombo.ItemsSource = ComponentCatalog.Items["Storage"];

            var allCombos = new[] { CpuCombo, GpuCombo, RamCombo, PsuCombo, MbCombo, StorageCombo };
            foreach (var c in allCombos)
            {
                c.DisplayMemberPath = "Name";
                c.SelectedIndex = 0;
            }
            Combo_SelectionChanged(CpuCombo, null);
            Combo_SelectionChanged(GpuCombo, null);
            Combo_SelectionChanged(RamCombo, null);
            Combo_SelectionChanged(PsuCombo, null);
            Combo_SelectionChanged(MbCombo, null);
            Combo_SelectionChanged(StorageCombo, null);
        }

        private void Combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox combo && combo.SelectedItem is PCComponent comp)
            {
                selected[comp.Type] = comp;
                switch (combo.Name)
                {
                    case "CpuCombo": CpuSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                    case "GpuCombo": GpuSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                    case "RamCombo": RamSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                    case "PsuCombo": PsuSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                    case "MbCombo": MbSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                    case "StorageCombo": StorageSelected.Text = $"{comp.Name} — {comp.Price:N0} р"; break;
                }
                UpdateTotal();
            }
        }

        private void AddManual_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string type)
            {
                TextBox nameBox = null, priceBox = null;

                switch (type)
                {
                    case "Процессор": nameBox = CpuNameText; priceBox = CpuPriceText; break;
                    case "Видеокарта": nameBox = GpuNameText; priceBox = GpuPriceText; break;
                    case "Опер. память": nameBox = RamNameText; priceBox = RamPriceText; break;
                    case "Блок питания": nameBox = PsuNameText; priceBox = PsuPriceText; break;
                    case "Мат. плата": nameBox = MbNameText; priceBox = MbPriceText; break;
                    case "Накопитель": nameBox = StorageNameText; priceBox = StoragePriceText; break;
                }

                if (nameBox == null || string.IsNullOrWhiteSpace(nameBox.Text) || !decimal.TryParse(priceBox.Text, out decimal price))
                {
                    MessageBox.Show("Введите корректные данные!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var manual = new PCComponent(type, nameBox.Text.Trim(), price);
                selected[type] = manual;
                switch (type)
                {
                    case "Процессор": CpuCombo.SelectedIndex = -1; CpuSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                    case "Видеокарта": GpuCombo.SelectedIndex = -1; GpuSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                    case "Опер. память": RamCombo.SelectedIndex = -1; RamSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                    case "Блок питания": PsuCombo.SelectedIndex = -1; PsuSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                    case "Мат. плата": MbCombo.SelectedIndex = -1; MbSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                    case "Накопитель": StorageCombo.SelectedIndex = -1; StorageSelected.Text = $"{manual.Name} — {manual.Price:N0} р"; break;
                }

                nameBox.Clear();
                priceBox.Clear();
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = selected.Values.Sum(c => c.Price);
            TotalPriceText.Text = $"{total:N0} р";
        }
    }
}