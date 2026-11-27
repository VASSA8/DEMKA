using System;
using System.Linq;
using System.Windows;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private bool _isEdit;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _product = product;
            _isEdit = product != null;

            if (_isEdit)
            {
                TbArticle.Text = _product.Article;
                TbName.Text = _product.Name;
                TbPrice.Text = _product.Price.ToString();
                TbQuantity.Text = _product.StockQuantity.ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    if (_isEdit)
                    {
                        var productToUpdate = db.Products.FirstOrDefault(x => x.Id == _product.Id);
                        if (productToUpdate != null)
                        {
                            productToUpdate.Article = TbArticle.Text;
                            productToUpdate.Name = TbName.Text;
                            productToUpdate.Price = Convert.ToDecimal(TbPrice.Text);
                            productToUpdate.StockQuantity = Convert.ToInt32(TbQuantity.Text);
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        var add = new Product();
                        add.Article = TbArticle.Text;
                        add.Name = TbName.Text;
                        add.Price = Convert.ToDecimal(TbPrice.Text);
                        add.StockQuantity = Convert.ToInt32(TbQuantity.Text);
                        add.Unit = "шт.";

                        db.Products.Add(add);
                        db.SaveChanges();
                    }
                }
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}