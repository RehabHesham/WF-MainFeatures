namespace IntroToWF
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void LoginFn(object sender, EventArgs e)
        {
            // textBox1.Text
            this.Hide();
            NoteBook noteBook = new NoteBook(txt_username.Text);
            noteBook.MyProperty = 50;
            MessageBox.Show($"name: {txt_username.Text}, password: {txt_password.Text}");
            noteBook.ShowDialog();
            this.Close();
        }
    }
}
