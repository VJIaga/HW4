using HW3.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System;

namespace HW3;

public partial class MainWindow : Window
{
    private ObservableCollection<Product> products;
    private Product? updatingProduct;

    public MainWindow()
    {
        InitializeComponent();

        var categories = new List<string>
        {
            "Телефоны",
            "Ноутбуки",
            "Телевизоры"
        };

        ComboBoxCategoriesFilter.ItemsSource = categories;
        ComboBoxCategoriesAdd.ItemsSource = categories;
        ComboBoxCategoriesUpdate.ItemsSource = categories;

        products = new ObservableCollection<Product>
        {
            new Product { Name = "IPhone 15", Description = "Телефон Apple", Price = 100_000, Category = categories[0] },
            new Product { Name = "Xiaomi 13", Description = "Китайский телефон", Price = 40_000, Category = categories[0] },
            new Product { Name = "Huawei P60", Description = "Китайский телефон", Price = 50_000, Category = categories[0] },
            new Product { Name = "MacBook Air", Description = "Ноутбук от Apple", Price = 120_000, Category = categories[1] },
            new Product { Name = "Samsung TV", Description = "Очень большой телевизор", Price = 80_000, Category = categories[2] }
        };

        ListBoxProducts.ItemsSource = products;
    }

    private void ComboBoxCategoriesFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();

    private void TextBoxSearchString_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        if (TextBoxSearchString == null || ComboBoxCategoriesFilter == null || products == null) return;

        string searchString = TextBoxSearchString.Text ?? string.Empty;
        string selectedCategory = ComboBoxCategoriesFilter.SelectedItem as string ?? string.Empty;

        var filteredResult = products.Where(p =>
            (string.IsNullOrEmpty(searchString) ||
             p.Name.IndexOf(searchString, StringComparison.OrdinalIgnoreCase) >= 0 ||
             p.Description.IndexOf(searchString, StringComparison.OrdinalIgnoreCase) >= 0) &&
            (string.IsNullOrEmpty(selectedCategory) || p.Category == selectedCategory)
        ).ToList();

        ListBoxProducts.ItemsSource = filteredResult;
    }

    private void ButtonAddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TextBoxNameProduct.Text) ||
            !decimal.TryParse(TextBoxPriceProduct.Text, out decimal price))
        {
            MessageBox.Show("Проверьте правильность ввода данных (цена должна быть числом)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var product = new Product
        {
            Name = TextBoxNameProduct.Text,
            Description = TextBoxDescriptionProduct.Text,
            Price = price,
            Category = (string?)ComboBoxCategoriesAdd.SelectedItem ?? "Без категории"
        };

        products.Add(product);
        ClearFields(TextBoxNameProduct, TextBoxDescriptionProduct, TextBoxPriceProduct, ComboBoxCategoriesAdd);
    }

    private void ListBoxProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ListBoxProducts.SelectedItem is Product product)
        {
            UpdatingForm.Visibility = Visibility.Visible;

            TextBoxUpdateNameProduct.Text = product.Name;
            TextBoxUpdateDescriptionProduct.Text = product.Description;
            TextBoxUpdatePriceProduct.Text = product.Price.ToString();
            ComboBoxCategoriesUpdate.SelectedItem = product.Category;

            updatingProduct = product;
        }
    }

    private void ButtonUpdateProduct_Click(object sender, RoutedEventArgs e)
    {
        if (updatingProduct == null) return;

        if (!decimal.TryParse(TextBoxUpdatePriceProduct.Text, out decimal price))
        {
            MessageBox.Show("Введите корректную цену!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        updatingProduct.Name = TextBoxUpdateNameProduct.Text;
        updatingProduct.Description = TextBoxUpdateDescriptionProduct.Text;
        updatingProduct.Price = price;
        updatingProduct.Category = (string?)ComboBoxCategoriesUpdate.SelectedItem ?? "Без категории";

        ApplyFilter();

        ClearFields(TextBoxUpdateNameProduct, TextBoxUpdateDescriptionProduct, TextBoxUpdatePriceProduct, ComboBoxCategoriesUpdate);
        UpdatingForm.Visibility = Visibility.Hidden;
        updatingProduct = null;
    }

    private void ButtonHiddenUpdateProduct_Click(object sender, RoutedEventArgs e)
    {
        ClearFields(TextBoxUpdateNameProduct, TextBoxUpdateDescriptionProduct, TextBoxUpdatePriceProduct, ComboBoxCategoriesUpdate);
        UpdatingForm.Visibility = Visibility.Hidden;
        updatingProduct = null;
    }

    private void ButtonDelete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Product product)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить {product.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                products.Remove(product);
                ApplyFilter();
            }
        }
    }

    private static void ClearFields(TextBox textBoxName, TextBox textBoxDescription, TextBox textBoxPrice, ComboBox comboBoxCategories)
    {
        textBoxName.Text = string.Empty;
        textBoxDescription.Text = string.Empty;
        textBoxPrice.Text = string.Empty;
        comboBoxCategories.SelectedItem = null;
    }
}