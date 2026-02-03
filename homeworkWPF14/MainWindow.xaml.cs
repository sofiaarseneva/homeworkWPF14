using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace homeworkWPF14
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> products;
        public MainWindow()
        {
            InitializeComponent();
            products = new ObservableCollection<Product>();
            products.Add(new Product()
            {
                ProductName = "Бананы",
                ProductPrice = 100,
                ProductImage = "Data/banana.jpg",
                ProductCategory = ProductCategorys.Food
            });
            products.Add(new Product()
            {
                ProductName = "Яблоки",
                ProductPrice = 110,
                ProductImage = "Data/apple.jpg",
                ProductCategory = ProductCategorys.Food
            });
            products.Add(new Product()
            {
                ProductName = "Апельсины",
                ProductPrice = 120,
                ProductImage = "Data/orange.jpg",
                ProductCategory = ProductCategorys.Food
            });
            products.Add(new Product()
            {
                ProductName = "Пылесос",
                ProductPrice = 10000,
                ProductImage = "Data/cleaner.png",
                ProductCategory = ProductCategorys.Appliances
            });
            products.Add(new Product()
            {
                ProductName = "Утюг",
                ProductPrice = 4000,
                ProductImage = "Data/iron.jpg",
                ProductCategory = ProductCategorys.Appliances
            });
            products.Add(new Product()
            {
                ProductName = "Стиральная машина",
                ProductPrice = 50000,
                ProductImage = "Data/washing-machine.png",
                ProductCategory = ProductCategorys.Appliances
            });
            listBox.ItemsSource = products;
        }
    }
}
