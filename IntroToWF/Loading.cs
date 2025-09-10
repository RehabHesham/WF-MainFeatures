using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntroToWF
{
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            progress_loading.PerformStep();
            if(progress_loading.Value == progress_loading.Maximum)
            {
                timer.Stop();
                // open new form
                this.Hide();
                Login login = new Login();
                login.ShowDialog();
                MessageBox.Show("new form closed");
                //
                this.Close();

            }
        }

        private void Loading_Load(object sender, EventArgs e)
        {
            timer.Start();
        }
    }
}
