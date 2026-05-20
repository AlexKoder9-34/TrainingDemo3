namespace Training3
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        public void logInButton_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text;
            string password = passwordTextBox.Text;

            try
            {

                if (UsersController.LoginUser(login, password))
                {
                    ProductForm productForm = new ProductForm();
                    this.Hide();
                    productForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Ошибка: Неверный логин или пароль!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex}");
            }
        }

        public void guestButton_Click(Object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            this.Hide();
            productForm.ShowDialog();
        }
    }
}
