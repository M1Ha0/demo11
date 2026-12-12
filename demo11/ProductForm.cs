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
    public partial class ProductForm : Form
    {
        private List<Product> products;
        public static ProductForm instance;
        public static Usertable loginUser;
        public static List<Order> order = new List<Order>();
        public ProductForm()
        {
            InitializeComponent();
            instance = this;
            using (Demo1Context db = new Demo1Context())
            {
                products = db.Products.ToList();
                UpdateForm(products);
            }
        }
        private void UpdateForm(List<Product> list)
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach (Product product in list)
            {
                ProductControl pc = new ProductControl(product, this);
                pc.Top = y;
                panel1.Controls.Add(pc);
                y += pc.Height;
            }
        }
        public void UpdateCart()
        {
            if (order.Count != 0) label3.Visible = true;
            else label3.Visible = false;
        }
        private void ProductForm_Activated(object sender, EventArgs e)
        {
            if (loginUser != null)
            {
                label1.Visible = false;
                label2.Text = loginUser.Fio;
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShoppingСartForm shoppingСartForm = new ShoppingСartForm();
            shoppingСartForm.Show();
        }
        //сортировка по возрастанию и убыванию
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem!.ToString() == "Возр.")
            {
                List<Product> productsByPrice = products.OrderBy(p => p.Price).ToList();
                UpdateForm(productsByPrice);
            }
            else
            {
                List<Product> productsByPriceDesc = products.OrderByDescending(p => p.Price).ToList();
                UpdateForm(productsByPriceDesc);
            }
        }
        //фильтр по категории
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox2.SelectedIndex)
            {
                case 1:
                    List<Product> order1 = products.Where(p => p.Category == "").ToList();
                    UpdateForm(order1);
                    break;

                case 2:
                    List<Product> order2 = products.Where(p => p.Category == "").ToList();
                    UpdateForm(order2);
                    break;

                case 3:
                    List<Product> order3 = products.Where(p => p.Category == "").ToList();
                    UpdateForm(order3);
                    break;
                default:
                    UpdateForm(products);
                    break;
            }
        }
        //поиск
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length != 0)
            {
                List<Product> list = products.Where(p => 
                        p.Productname.Contains(textBox1.Text) ||
                        p.Decription.Contains(textBox1.Text) ||
                        p.Manufacture.Contains(textBox1.Text) ||
                        p.Category.Contains(textBox1.Text) ||
                        p.Articl.Contains(textBox1.Text)).ToList();
                UpdateForm(list);
            }
            else UpdateForm(products);
        }
    }
}
