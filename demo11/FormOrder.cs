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
    public partial class FormOrder : Form
    {
        private Product _product;
        public FormOrder(Product product)
        {
            InitializeComponent();
            _product = product;
            label1.Text = product.Category + " | " + product.Productname;
            label2.Text = "Производитель: " + product.Manufacture;
            label4.Text = "Поставщик: " + product.Manufacture;
            label3.Text = product.Decription;
            label5.Text = product.Price.ToString();
            label7.Text = product.Quantity.ToString() + " " + product.Unit;
            if (product.Img != "")
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + product.Img);
            using (Demo1Context db = new Demo1Context())
            {
                comboBox1.DataSource = db.Addres.ToList();
                comboBox1.DisplayMember = nameof(Addre.Ardes);
                comboBox1.ValueMember = nameof(Addre.Idardes);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            order.Dateorder = DateOnly.FromDateTime(DateTime.Now);
            order.Datedelever = DateOnly.FromDateTime(dateTimePicker1.Value.Date);
            order.Login = ProductForm.loginUser.Login;
            order.Quantity = int.Parse(textBox1.Text);
            order.Idadres = int.Parse(comboBox1.SelectedItem!.ToString()!);
            order.Articl = _product.Articl;
            using (Demo1Context db = new Demo1Context())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Cod > max) max = item.Cod;
                }
                order.Cod = max + 1;
            }
            using (Demo1Context db = new Demo1Context())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Number > max) max = item.Number;
                }
                order.Number = max + 1;
            }
            order.Status = "Новый";
            ProductForm.order.Add(order);
            ProductForm.instance.UpdateCart();
            this.Close();
        }
    }
}
