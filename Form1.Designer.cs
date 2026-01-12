namespace NoteEditor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            Newcategory = new Button();
            comboBoxCategory = new ComboBox();
            TimePicker = new DateTimePicker();
            Reminder = new Label();
            datePicker = new DateTimePicker();
            title = new TextBox();
            titleLable = new Label();
            Category = new Label();
            content = new RichTextBox();
            savebtn = new Button();
            cancelbtn = new Button();
            AddNewTextbtn = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(Newcategory);
            panel1.Controls.Add(comboBoxCategory);
            panel1.Controls.Add(TimePicker);
            panel1.Controls.Add(Reminder);
            panel1.Controls.Add(datePicker);
            panel1.Controls.Add(title);
            panel1.Controls.Add(titleLable);
            panel1.Controls.Add(Category);
            panel1.Location = new Point(18, 3);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(600, 107);
            panel1.TabIndex = 0;
            // 
            // Newcategory
            // 
            Newcategory.BackColor = Color.MediumOrchid;
            Newcategory.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Newcategory.ForeColor = SystemColors.HighlightText;
            Newcategory.Location = new Point(18, 58);
            Newcategory.Margin = new Padding(3, 2, 3, 2);
            Newcategory.Name = "Newcategory";
            Newcategory.Size = new Size(301, 32);
            Newcategory.TabIndex = 13;
            Newcategory.Text = "Add New Category";
            Newcategory.UseVisualStyleBackColor = false;
            Newcategory.Click += Newcategory_Click;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(354, 8);
            comboBoxCategory.Margin = new Padding(3, 2, 3, 2);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(202, 23);
            comboBoxCategory.TabIndex = 12;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // TimePicker
            // 
            TimePicker.CustomFormat = "hh:mm tt";
            TimePicker.Location = new Point(450, 73);
            TimePicker.Margin = new Padding(3, 2, 3, 2);
            TimePicker.Name = "TimePicker";
            TimePicker.Size = new Size(106, 23);
            TimePicker.TabIndex = 11;
            // 
            // Reminder
            // 
            Reminder.AutoSize = true;
            Reminder.BackColor = Color.LightSeaGreen;
            Reminder.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Reminder.ForeColor = SystemColors.HighlightText;
            Reminder.Location = new Point(334, 58);
            Reminder.Name = "Reminder";
            Reminder.Size = new Size(98, 25);
            Reminder.TabIndex = 10;
            Reminder.Text = "Reminder";
            // 
            // datePicker
            // 
            datePicker.CustomFormat = "dd/MM/yyyy ";
            datePicker.Location = new Point(450, 44);
            datePicker.Margin = new Padding(3, 2, 3, 2);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(106, 23);
            datePicker.TabIndex = 6;
            // 
            // title
            // 
            title.BackColor = SystemColors.Window;
            title.BorderStyle = BorderStyle.None;
            title.Location = new Point(74, 15);
            title.Margin = new Padding(3, 2, 3, 2);
            title.Name = "title";
            title.Size = new Size(121, 16);
            title.TabIndex = 5;
            // 
            // titleLable
            // 
            titleLable.AutoSize = true;
            titleLable.BackColor = Color.LightSeaGreen;
            titleLable.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLable.ForeColor = SystemColors.HighlightText;
            titleLable.Location = new Point(18, 8);
            titleLable.Name = "titleLable";
            titleLable.Size = new Size(50, 25);
            titleLable.TabIndex = 4;
            titleLable.Text = "Title";
            // 
            // Category
            // 
            Category.AutoSize = true;
            Category.BackColor = Color.LightSeaGreen;
            Category.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Category.ForeColor = SystemColors.HighlightText;
            Category.Location = new Point(236, 8);
            Category.Name = "Category";
            Category.Size = new Size(94, 25);
            Category.TabIndex = 0;
            Category.Text = "Category";
            // 
            // content
            // 
            content.Location = new Point(12, 114);
            content.Margin = new Padding(3, 2, 3, 2);
            content.Name = "content";
            content.Size = new Size(420, 168);
            content.TabIndex = 6;
            content.Text = "";
            // 
            // savebtn
            // 
            savebtn.BackColor = Color.IndianRed;
            savebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savebtn.ForeColor = SystemColors.HighlightText;
            savebtn.Location = new Point(447, 197);
            savebtn.Margin = new Padding(3, 2, 3, 2);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(107, 33);
            savebtn.TabIndex = 7;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = false;
            savebtn.Click += save_Click;
            // 
            // cancelbtn
            // 
            cancelbtn.BackColor = Color.IndianRed;
            cancelbtn.DialogResult = DialogResult.Cancel;
            cancelbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cancelbtn.ForeColor = SystemColors.HighlightText;
            cancelbtn.Location = new Point(513, 310);
            cancelbtn.Margin = new Padding(3, 2, 3, 2);
            cancelbtn.Name = "cancelbtn";
            cancelbtn.Size = new Size(105, 33);
            cancelbtn.TabIndex = 8;
            cancelbtn.Text = "Cancel";
            cancelbtn.UseVisualStyleBackColor = false;
            cancelbtn.Click += canclebtn_Click;
            // 
            // AddNewTextbtn
            // 
            AddNewTextbtn.BackColor = Color.IndianRed;
            AddNewTextbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddNewTextbtn.ForeColor = SystemColors.HighlightText;
            AddNewTextbtn.Location = new Point(447, 124);
            AddNewTextbtn.Margin = new Padding(3, 2, 3, 2);
            AddNewTextbtn.Name = "AddNewTextbtn";
            AddNewTextbtn.Size = new Size(105, 33);
            AddNewTextbtn.TabIndex = 9;
            AddNewTextbtn.Text = "Add New Text";
            AddNewTextbtn.UseVisualStyleBackColor = false;
            AddNewTextbtn.Click += AddNewTextbtn_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(586, 282);
            Controls.Add(AddNewTextbtn);
            Controls.Add(cancelbtn);
            Controls.Add(savebtn);
            Controls.Add(content);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label Category;
        //private Label reminder;
        private TextBox title;
        private Label titleLable;
        public RichTextBox content;
        private Button savebtn;
        private DateTimePicker datePicker;
        private Button cancelbtn;
        private Label Reminder;
        private DateTimePicker TimePicker;
        private Button AddNewTextbtn;
        private ComboBox comboBoxCategory;
        private Button Newcategory;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
