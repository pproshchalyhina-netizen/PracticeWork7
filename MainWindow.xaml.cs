using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;
using System.Linq;

namespace PracticeWork7
{
    public sealed partial class MainWindow : Window
    {
        private AppDbContext _db = new AppDbContext();
        public ObservableCollection<ClothingItem> Items { get; set; }

        public MainWindow()
        {
            this.InitializeComponent();
            _db.Database.EnsureCreated(); // Автоматичне створення таблиць при запуску
            RefreshList();
        }

        private void RefreshList()
        {
            Items = new ObservableCollection<ClothingItem>(_db.Clothes.ToList());
            ItemsListView.ItemsSource = Items;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            _db.Clothes.Add(new ClothingItem { Brand = "Adidas", Model = "T-Shirt", Color = "Білий", Size = "L" });
            _db.SaveChanges();
            RefreshList();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsListView.SelectedItem is ClothingItem selected)
            {
                selected.Model += " (Updated)";
                _db.Clothes.Update(selected);
                _db.SaveChanges();
                RefreshList();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsListView.SelectedItem is ClothingItem selected)
            {
                _db.Clothes.Remove(selected);
                _db.SaveChanges();
                RefreshList();
            }
        }
    }
}