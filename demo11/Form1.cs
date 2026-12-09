using demo11.Models;
namespace demo11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            using (Demo1Context db = new Demo1Context())
            {
                Usertable user = db.Usertables.FirstOrDefault(p => p.Login == textBoxLogin.Text)!;
                if (user != null)
                {
                    ProductForm.loginUser = user;
                    ProductForm.instance.Show();
                    this.Close();

                }
                else MessageBox.Show("Пользователя с таким логином не существует!");
            }
        }
    }
}
