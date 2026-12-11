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

        //private void label3_Click(object sender, EventArgs e)
        //{
        //    ShoppingСartForm shoppingСartForm = new ShoppingСartForm();
        //    shoppingСartForm.Show();
        //}
    }
}
