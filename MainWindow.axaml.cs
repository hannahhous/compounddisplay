using Avalonia.Controls;
using System.Collections.ObjectModel;

namespace AvaloniaApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<IonizationEntry> IonizationData { get; set; }
        public ObservableCollection<SolubilityEntry> SolubilityData { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // Initialize sample data
            IonizationData = new ObservableCollection<IonizationEntry>
            {
                new IonizationEntry { AcidBase = "Acid", PKa = "7.5" },
                new IonizationEntry { AcidBase = "Base", PKa = "4.3" },
                new IonizationEntry { AcidBase = "Base", PKa = "2.1" }
            };

            SolubilityData = new ObservableCollection<SolubilityEntry>
            {
                new SolubilityEntry { PH = "1", Solubility = "0.45" },
                new SolubilityEntry { PH = "4", Solubility = "0.2" },
                new SolubilityEntry { PH = "7", Solubility = "0.1" },
                new SolubilityEntry { PH = "10", Solubility = "5" }
            };

            Products = new ObservableCollection<Product>
            {
                new Product { Sku = "PROD-001", ProductName = "Laptop Pro", Category = "Electronics", Price = 1299.99m, Stock = 45 },
                new Product { Sku = "PROD-002", ProductName = "Wireless Mouse", Category = "Accessories", Price = 29.99m, Stock = 200 },
                new Product { Sku = "PROD-003", ProductName = "USB-C Cable", Category = "Cables", Price = 15.99m, Stock = 350 },
                new Product { Sku = "PROD-004", ProductName = "Monitor 27\"", Category = "Electronics", Price = 399.99m, Stock = 30 },
                new Product { Sku = "PROD-005", ProductName = "Keyboard Mechanical", Category = "Accessories", Price = 129.99m, Stock = 75 }
            };
        }
    }

    public class IonizationEntry
    {
        public string AcidBase { get; set; } = string.Empty;
        public string PKa { get; set; } = string.Empty;
    }

    public class SolubilityEntry
    {
        public string PH { get; set; } = string.Empty;
        public string Solubility { get; set; } = string.Empty;
    }

    public class Product
    {
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}