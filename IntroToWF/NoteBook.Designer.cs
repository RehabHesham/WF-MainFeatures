namespace IntroToWF
{
    partial class NoteBook
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NoteBook));
            statusStrip1 = new StatusStrip();
            statusStrip_username = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            fontToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripLabel1 = new ToolStripLabel();
            rtb_content = new RichTextBox();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            fontDialog1 = new FontDialog();
            colorDialog1 = new ColorDialog();
            txt_name = new TextBox();
            nud_age = new NumericUpDown();
            dtp_birthdate = new DateTimePicker();
            rb_female = new RadioButton();
            rb_male = new RadioButton();
            cb_reading = new CheckBox();
            ck_writing = new CheckBox();
            ck_sprots = new CheckBox();
            cb_track = new ComboBox();
            lbl_name = new Label();
            lbl_age = new Label();
            lbl_birthDate = new Label();
            lbl_Track = new Label();
            Submit = new Button();
            groupBox1 = new GroupBox();
            gb_hobbies = new GroupBox();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_age).BeginInit();
            groupBox1.SuspendLayout();
            gb_hobbies.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusStrip_username });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusStrip_username
            // 
            statusStrip_username.Name = "statusStrip_username";
            statusStrip_username.Size = new Size(118, 17);
            statusStrip_username.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, toolStripSeparator1, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator2, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(114, 22);
            newToolStripMenuItem.Text = "New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(114, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(111, 6);
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(114, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(114, 22);
            saveAsToolStripMenuItem.Text = "Save As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(111, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(114, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fontToolStripMenuItem, colorToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // fontToolStripMenuItem
            // 
            fontToolStripMenuItem.Name = "fontToolStripMenuItem";
            fontToolStripMenuItem.Size = new Size(103, 22);
            fontToolStripMenuItem.Text = "Font";
            fontToolStripMenuItem.Click += fontToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(103, 22);
            colorToolStripMenuItem.Text = "Color";
            colorToolStripMenuItem.Click += colorToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripLabel1 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(35, 22);
            toolStripButton1.Text = "Font";
            toolStripButton1.Click += fontToolStripMenuItem_Click;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(36, 22);
            toolStripLabel1.Text = "Color";
            toolStripLabel1.Click += colorToolStripMenuItem_Click;
            // 
            // rtb_content
            // 
            rtb_content.Dock = DockStyle.Left;
            rtb_content.Location = new Point(0, 49);
            rtb_content.Name = "rtb_content";
            rtb_content.Size = new Size(470, 379);
            rtb_content.TabIndex = 3;
            rtb_content.Text = "";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(629, 57);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(120, 23);
            txt_name.TabIndex = 4;
            // 
            // nud_age
            // 
            nud_age.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nud_age.Location = new Point(629, 95);
            nud_age.Maximum = new decimal(new int[] { 35, 0, 0, 0 });
            nud_age.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
            nud_age.Name = "nud_age";
            nud_age.Size = new Size(120, 23);
            nud_age.TabIndex = 5;
            nud_age.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // dtp_birthdate
            // 
            dtp_birthdate.Format = DateTimePickerFormat.Short;
            dtp_birthdate.Location = new Point(629, 137);
            dtp_birthdate.MaxDate = new DateTime(2025, 12, 31, 0, 0, 0, 0);
            dtp_birthdate.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtp_birthdate.Name = "dtp_birthdate";
            dtp_birthdate.Size = new Size(141, 23);
            dtp_birthdate.TabIndex = 6;
            // 
            // rb_female
            // 
            rb_female.AutoSize = true;
            rb_female.Checked = true;
            rb_female.Location = new Point(6, 33);
            rb_female.Name = "rb_female";
            rb_female.Size = new Size(63, 19);
            rb_female.TabIndex = 7;
            rb_female.TabStop = true;
            rb_female.Text = "Female";
            rb_female.UseVisualStyleBackColor = true;
            // 
            // rb_male
            // 
            rb_male.AutoSize = true;
            rb_male.Location = new Point(104, 36);
            rb_male.Name = "rb_male";
            rb_male.Size = new Size(51, 19);
            rb_male.TabIndex = 8;
            rb_male.Text = "Male";
            rb_male.UseVisualStyleBackColor = true;
            // 
            // cb_reading
            // 
            cb_reading.AutoSize = true;
            cb_reading.Location = new Point(6, 39);
            cb_reading.Name = "cb_reading";
            cb_reading.Size = new Size(69, 19);
            cb_reading.TabIndex = 9;
            cb_reading.Text = "Reading";
            cb_reading.UseVisualStyleBackColor = true;
            // 
            // ck_writing
            // 
            ck_writing.AutoSize = true;
            ck_writing.Location = new Point(79, 39);
            ck_writing.Name = "ck_writing";
            ck_writing.Size = new Size(65, 19);
            ck_writing.TabIndex = 10;
            ck_writing.Text = "Writing";
            ck_writing.UseVisualStyleBackColor = true;
            // 
            // ck_sprots
            // 
            ck_sprots.AutoSize = true;
            ck_sprots.Location = new Point(169, 39);
            ck_sprots.Name = "ck_sprots";
            ck_sprots.Size = new Size(59, 19);
            ck_sprots.TabIndex = 11;
            ck_sprots.Text = "Sports";
            ck_sprots.UseVisualStyleBackColor = true;
            // 
            // cb_track
            // 
            cb_track.FormattingEnabled = true;
            cb_track.Items.AddRange(new object[] { "Dot Net", "PHP", "Mearn" });
            cb_track.Location = new Point(630, 344);
            cb_track.Name = "cb_track";
            cb_track.Size = new Size(121, 23);
            cb_track.TabIndex = 12;
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Location = new Point(531, 57);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(39, 15);
            lbl_name.TabIndex = 13;
            lbl_name.Text = "Name";
            // 
            // lbl_age
            // 
            lbl_age.AutoSize = true;
            lbl_age.Location = new Point(531, 103);
            lbl_age.Name = "lbl_age";
            lbl_age.Size = new Size(28, 15);
            lbl_age.TabIndex = 14;
            lbl_age.Text = "Age";
            // 
            // lbl_birthDate
            // 
            lbl_birthDate.AutoSize = true;
            lbl_birthDate.Location = new Point(536, 143);
            lbl_birthDate.Name = "lbl_birthDate";
            lbl_birthDate.Size = new Size(55, 15);
            lbl_birthDate.TabIndex = 15;
            lbl_birthDate.Text = "Birthdate";
            // 
            // lbl_Track
            // 
            lbl_Track.AutoSize = true;
            lbl_Track.Location = new Point(548, 349);
            lbl_Track.Name = "lbl_Track";
            lbl_Track.Size = new Size(34, 15);
            lbl_Track.TabIndex = 18;
            lbl_Track.Text = "Track";
            // 
            // Submit
            // 
            Submit.Location = new Point(605, 389);
            Submit.Name = "Submit";
            Submit.Size = new Size(75, 23);
            Submit.TabIndex = 19;
            Submit.Text = "submit";
            Submit.UseVisualStyleBackColor = true;
            Submit.Click += Submit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rb_female);
            groupBox1.Controls.Add(rb_male);
            groupBox1.Location = new Point(536, 173);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 65);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gender";
            // 
            // gb_hobbies
            // 
            gb_hobbies.Controls.Add(cb_reading);
            gb_hobbies.Controls.Add(ck_writing);
            gb_hobbies.Controls.Add(ck_sprots);
            gb_hobbies.Location = new Point(536, 244);
            gb_hobbies.Name = "gb_hobbies";
            gb_hobbies.Size = new Size(234, 76);
            gb_hobbies.TabIndex = 23;
            gb_hobbies.TabStop = false;
            gb_hobbies.Text = "Hobbies";
            // 
            // NoteBook
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gb_hobbies);
            Controls.Add(groupBox1);
            Controls.Add(Submit);
            Controls.Add(lbl_Track);
            Controls.Add(lbl_birthDate);
            Controls.Add(lbl_age);
            Controls.Add(lbl_name);
            Controls.Add(cb_track);
            Controls.Add(dtp_birthdate);
            Controls.Add(nud_age);
            Controls.Add(txt_name);
            Controls.Add(rtb_content);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "NoteBook";
            Text = "NoteBook";
            Load += NoteBook_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_age).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gb_hobbies.ResumeLayout(false);
            gb_hobbies.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusStrip_username;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem fontToolStripMenuItem;
        private ToolStripMenuItem colorToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripLabel toolStripLabel1;
        private RichTextBox rtb_content;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
        private FontDialog fontDialog1;
        private ColorDialog colorDialog1;
        private TextBox txt_name;
        private NumericUpDown nud_age;
        private DateTimePicker dtp_birthdate;
        private RadioButton rb_female;
        private RadioButton rb_male;
        private CheckBox cb_reading;
        private CheckBox ck_writing;
        private CheckBox ck_sprots;
        private ComboBox cb_track;
        private Label lbl_name;
        private Label lbl_age;
        private Label lbl_birthDate;
        private Label lbl_Track;
        private Button Submit;
        private GroupBox groupBox1;
        private GroupBox gb_hobbies;
    }
}