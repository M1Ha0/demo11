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
    public partial class ShoppingСartForm : Form
    {
        public ShoppingСartForm()
        {
            InitializeComponent();
            UpdateForm();
        }

        public void UpdateForm()
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach (Order order in ProductForm.order)
            {
                CartControl pc = new CartControl(order, this);
                pc.Top = y;
                panel1.Controls.Add(pc);
                y += pc.Height;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Demo1Context db=new Demo1Context())
            {
                db.Orders.AddRange(ProductForm.order);
                db.SaveChanges();
                ProductForm.order.Clear();
                MessageBox.Show("Заказ успешно создан!");
                this.Close();
            }
        }
    }
}
