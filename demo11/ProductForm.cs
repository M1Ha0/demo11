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
            label3.Visible = false;
            comboBox1.Visible = false;
            comboBox2.Visible = false;
            textBox1.Visible = false;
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
                comboBox1.Visible = true;
                comboBox2.Visible = true;
                comboBox2.SelectedIndex = 0;
                textBox1.Visible = true;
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
                    List<Product> order1 = products.Where(p => p.Category == "Защита лица, глаз, головы").ToList();
                    UpdateForm(order1);
                    break;

                case 2:
                    List<Product> order2 = products.Where(p => p.Category == "Стеновые и фасадные материалы").ToList();
                    UpdateForm(order2);
                    break;

                case 3:
                    List<Product> order3 = products.Where(p => p.Category == "Общестроительные материалы").ToList();
                    UpdateForm(order3);
                    break;
                case 4:
                    List<Product> order4 = products.Where(p => p.Category == "Ручной инструмент").ToList();
                    UpdateForm(order4);
                    break;
                case 5:
                    List<Product> order5 = products.Where(p => p.Category == "Сухие строительные смеси и гидроизоляция").ToList();
                    UpdateForm(order5);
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
