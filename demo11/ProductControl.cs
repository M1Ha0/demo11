using demo11.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace demo11
{
    public partial class ProductControl : UserControl
    {
        private Product product;
        private ProductForm productForm;

        public ProductControl(Product _product, ProductForm _productForm)
        {
            InitializeComponent();
            this.productForm = _productForm;
            product = _product;
            try
            {
                label1.Text = product.Category + " | " + product.Productname;
                label3.Text = product.Decription;
                label4.Text ="Производитель: " + product.Manufacture;
                label5.Text= "Поставщик: " + product.Manufacture;
                label6.Text = "Цена: " + product.Price.ToString();
                if (product.Quantity == 0)
                {
                    this.BackColor = Color.LightBlue;
                }

                if (product.Sale > 12)
                {
                    this.BackColor = Color.FromArgb(255,0xf4,0xa4,0x60);
                }

                if (product.Sale != 0)
                {
                    label6.ForeColor = Color.Red;
                    label6.Font = new Font(label6.Font, FontStyle.Strikeout);
                    var price = product.Price*(1f-product.Sale/100f);
                    label8.Text = price.ToString("F2");
                }
                else
                {
                    label8.Visible = false;
                }
                label7.Text=product.Quantity.ToString()+" "+product.Unit;
                label9.Text=product.Sale.ToString()+"%";
                if (product.Img != "")
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + product.Img);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ProductControl_DoubleClick(object sender, EventArgs e)
        {
            if (ProductForm.loginUser != null)
            {
                FormOrder formOrder = new FormOrder(product);
                formOrder.ShowDialog();
            }
        }
    }
}
