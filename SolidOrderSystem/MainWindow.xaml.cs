using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;


namespace SolidOrderSystem
{
    public class Order
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
    }
    public interface IDatabase
    {
        void save(Order order);
        List<Order> GetAll();
    }
    public interface IDiscount
    {
        decimal Apply(decimal amount);
    }
    public class TenPercentDiscount : IDiscount
    {
        public decimal Apply(decimal amount) => amount * 0.9m;
    }
    public class JsonFileDatabase : IDatabase
    {
        private const string FileName = "orders.json";

        void IDatabase.save(Order order)
        {
            Save(order);
        }

        public void Save(Order order)
        {
            var orders = GetAll();
            order.Id = orders.Count > 0 ? orders.Max(o => o.Id) + 1 : 1;
            orders.Add(order);
            File.WriteAllText(FileName, JsonSerializer.Serialize(orders));
        }

        public List<Order> GetAll()
        {
            if (!File.Exists(FileName)) return new List<Order>();
            var json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<List<Order>>(json) ?? new List<Order>();
        }

    }
    public partial class MainWindow : Window
    {
        private readonly IDatabase _database = new JsonFileDatabase();
        private readonly IDiscount _discount = new TenPercentDiscount();

        public MainWindow()
        {
            InitializeComponent();
            RefreshUI();
        }
        private void Process_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal rawAmount))
            {
                decimal discountedAmount = _discount.Apply(rawAmount);
                Order newOrder = new Order { Amount = discountedAmount };

                _database.save(newOrder);

                MessageBox.Show($"Success! Final amount: {discountedAmount:C}");
                AmountInput.Clear();
                RefreshUI();
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }
        private void RefreshUI()
        {
            OrderList.ItemsSource = _database.GetAll();
            
        }
    }
}
