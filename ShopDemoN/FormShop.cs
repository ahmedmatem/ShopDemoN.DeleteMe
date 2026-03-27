using Microsoft.EntityFrameworkCore;
using ShopDemoN.Data;
using ShopDemoN.Data.Models;

namespace ShopDemoN
{
    public partial class FormShop : Form
    {
        public FormShop()
        {
            InitializeComponent();
        }

        private void FormShop_Load(object sender, EventArgs e)
        {
            LoadCategoriesInTable();
            LoadProductsInTable();
        }

        private List<Category> LoadCategoriesFromDb()
        {
            using (var context = new ShopDemoDbContext())
            {
                return context.Categories.ToList();
            }
        }

        private List<Product> LoadProductsFromDb()
        {
            using (var context = new ShopDemoDbContext())
            {
                return context.Products.ToList();
            }
        }

        private void LoadCategoriesInTable()
        {
            var categories = LoadCategoriesFromDb();
            categoryBindingSource.DataSource = categories;
        }

        private void LoadProductsInTable()
        {
            var products = LoadProductsFromDb();
            productBindingSource.DataSource = products;
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            var filterText = textBoxFilter.Text.Trim();
            if (string.IsNullOrEmpty(filterText))
            {
                labelFilterResult.Visible = false;
                LoadCategoriesInTable();
                return;
            }
            using (var context = new ShopDemoDbContext())
            {
                var filteredCategories = context.Categories
                    .Where(c => c.CategoryName.Contains(filterText))
                    .ToList();
                labelFilterResult.Text = $"Намерени са {filteredCategories.Count} категории.";
                labelFilterResult.Visible = true;
                categoryBindingSource.DataSource = filteredCategories;
            }
        }

        private void categories_SelectionChanged(object sender, EventArgs e)
        {
            var selectedCategory = (Category)categoryBindingSource.Current;
            if (selectedCategory is null) return;
            using (var context = new ShopDemoDbContext())
            {
                // I-ви начин
                //var selectedCategoryProducts = context.Products
                //    .Where(p => p.CategoryId == selectedCategory.CategoryId)
                //    .ToList();
                //productBindingSource.DataSource = selectedCategoryProducts;

                // II-ри начин
                var selectedCategoryWithProducts = context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefault(c => c.CategoryId == selectedCategory.CategoryId);
                if (selectedCategoryWithProducts is not null)
                {
                    productBindingSource.DataSource = selectedCategoryWithProducts.Products.ToList();
                }

            }
        }

        private void SortSelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedIndex = comboBoxSort.SelectedIndex;
            List<Category> sortedCategories = SortCategories(selectedIndex);
            categoryBindingSource.DataSource = sortedCategories;
        }

        private List<Category> SortCategories(int selectedIndex)
        {
            var filterText = textBoxFilter.Text.Trim();
            using (var context = new ShopDemoDbContext())
            {
                var filteredCategories = context.Categories
                    .Where(c => c.CategoryName.Contains(filterText));
                switch (selectedIndex)
                {
                    case 0:
                        // сортиране по име на категория (А->Я)
                        return filteredCategories.OrderBy(c => c.CategoryName).ToList();
                    case 1:
                        // сортиране по име на категория (Я->А)
                        return filteredCategories.OrderByDescending(c => c.CategoryName).ToList();
                    default:
                        // неопределено сортиране
                        return filteredCategories.ToList();
                }
            }
        }
    }
}
