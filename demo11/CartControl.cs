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
    public partial class CartControl : UserControl
    {
        private Order _order;
        private ShoppingСartForm shoppingСartForm;
        public CartControl(Order order, ShoppingСartForm shoppingСart)
        {
            InitializeComponent();
            _order = order;
            shoppingСartForm = shoppingСart;
            label1.Text = order.Articl;
            label2.Text = order.Quantity.ToString();
            label3.Text = "Дата заказа: "+order.Dateorder.ToString();
            label4.Text = "Дата доставки: " + order.Datedelever.ToString();
            using (Demo1Context db = new Demo1Context())
            {
                
                    string? image = db.Products.FirstOrDefault(p => p.Articl == order.Articl)!.Img;
                if (image != "")
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + image);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ProductForm.order.Remove(_order);
            shoppingСartForm.UpdateForm();
            ProductForm.instance.UpdateCart();
        }
    }
}
