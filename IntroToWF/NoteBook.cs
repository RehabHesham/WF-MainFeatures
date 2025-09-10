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
    public partial class NoteBook : Form
    {
        public int MyProperty;
        private string UserName { get; set; }
        public NoteBook(string username)
        {
            UserName = username;
            InitializeComponent();
        }

        private void NoteBook_Load(object sender, EventArgs e)
        {
            statusStrip_username.Text = $"Welcome, {UserName}";

            List<string> tracks = new List<string>()
            {
                "DotNet","PHP","Mearn","test"
            };
            cb_track.DataSource = tracks;
        }
        private string FilePath { get; set; } = string.Empty;
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FilePath != "")
            {
                rtb_content.SaveFile(FilePath);
            }
            else
            {
                saveAsToolStripMenuItem_Click(null, null);
            }
            rtb_content.Clear();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb_content.SaveFile(saveFileDialog1.FileName);
            }
            rtb_content.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb_content.LoadFile(openFileDialog1.FileName);
                FilePath = openFileDialog1.FileName;
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtb_content.Text != "")
            {
                saveToolStripMenuItem_Click(null, null);
            }
            rtb_content.Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to Exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                if (rtb_content.SelectedText != "")
                {
                    rtb_content.SelectionFont = fontDialog1.Font;
                }
                else
                {
                    rtb_content.Font = fontDialog1.Font;
                }
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (rtb_content.SelectedText != "")
                {
                    rtb_content.SelectionColor = colorDialog1.Color;
                }
                else
                {
                    rtb_content.ForeColor = colorDialog1.Color;
                }
            }
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            rtb_content.Text += "\n===========================\n";
            rtb_content.Text += $"Name: {txt_name.Text}\n";
            rtb_content.Text += $"Age: {nud_age.Value.ToString()}\n";
            rtb_content.Text += $"Birthdate: {dtp_birthdate.Value.Date.ToString()}\n";
            rtb_content.Text += $"Gender: {((rb_female.Checked)? "Female":"Male") }\n";
            
            rtb_content.Text += $"Hobbies: ";
            foreach(Control ctrl in gb_hobbies.Controls)
            {
               if( ctrl is CheckBox checkBox  &&  checkBox.Checked == true)
                {
                    rtb_content.Text += $"{checkBox.Text}, ";
                }
            }
            rtb_content.Text += "\n";

            rtb_content.Text += $"Track: {cb_track.SelectedValue}\n";
            



        }
    }
}
