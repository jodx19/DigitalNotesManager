namespace assignment4
{
    partial class Form2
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
            label1 = new Label();
            label2 = new Label();
            format = new GroupBox();
            underlinebtn = new CheckBox();
            italicbtn = new CheckBox();
            boldbox = new CheckBox();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            color = new GroupBox();
            Blue = new RadioButton();
            green = new RadioButton();
            red = new RadioButton();
            okbtn = new Button();
            format.SuspendLayout();
            color.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightSeaGreen;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 14);
            label1.Name = "label1";
            label1.Size = new Size(44, 21);
            label1.TabIndex = 0;
            label1.Text = "Font";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightSeaGreen;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(176, 14);
            label2.Name = "label2";
            label2.Size = new Size(41, 21);
            label2.TabIndex = 0;
            label2.Text = "Size";
            // 
            // format
            // 
            format.Controls.Add(underlinebtn);
            format.Controls.Add(italicbtn);
            format.Controls.Add(boldbox);
            format.Location = new Point(12, 83);
            format.Name = "format";
            format.Size = new Size(145, 101);
            format.TabIndex = 1;
            format.TabStop = false;
            format.Text = "Format";
            // 
            // underlinebtn
            // 
            underlinebtn.AutoSize = true;
            underlinebtn.Location = new Point(12, 75);
            underlinebtn.Name = "underlinebtn";
            underlinebtn.Size = new Size(80, 19);
            underlinebtn.TabIndex = 2;
            underlinebtn.Tag = "4";
            underlinebtn.Text = "UnderLine";
            underlinebtn.UseVisualStyleBackColor = true;
            underlinebtn.CheckedChanged += fonttype_CheckedChanged;
            // 
            // italicbtn
            // 
            italicbtn.AutoSize = true;
            italicbtn.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            italicbtn.Location = new Point(12, 46);
            italicbtn.Name = "italicbtn";
            italicbtn.Size = new Size(51, 19);
            italicbtn.TabIndex = 1;
            italicbtn.Tag = "2";
            italicbtn.Text = "Italic";
            italicbtn.UseVisualStyleBackColor = true;
            italicbtn.CheckedChanged += fonttype_CheckedChanged;
            // 
            // boldbox
            // 
            boldbox.AutoSize = true;
            boldbox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            boldbox.Location = new Point(12, 21);
            boldbox.Name = "boldbox";
            boldbox.Size = new Size(51, 19);
            boldbox.TabIndex = 0;
            boldbox.Tag = "1";
            boldbox.Text = "Bold";
            boldbox.UseVisualStyleBackColor = true;
            boldbox.CheckedChanged += fonttype_CheckedChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(32, 41);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(205, 39);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(118, 23);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // color
            // 
            color.Controls.Add(Blue);
            color.Controls.Add(green);
            color.Controls.Add(red);
            color.Location = new Point(205, 87);
            color.Name = "color";
            color.Size = new Size(87, 95);
            color.TabIndex = 4;
            color.TabStop = false;
            color.Text = "Color";
            // 
            // Blue
            // 
            Blue.AutoSize = true;
            Blue.ForeColor = Color.FromArgb(0, 0, 192);
            Blue.Location = new Point(17, 75);
            Blue.Name = "Blue";
            Blue.Size = new Size(48, 19);
            Blue.TabIndex = 2;
            Blue.TabStop = true;
            Blue.Text = "Blue";
            Blue.UseVisualStyleBackColor = true;
            Blue.CheckedChanged += fontcolor_CheckedChanged;
            // 
            // green
            // 
            green.AutoSize = true;
            green.ForeColor = Color.FromArgb(0, 192, 0);
            green.Location = new Point(17, 50);
            green.Name = "green";
            green.Size = new Size(56, 19);
            green.TabIndex = 1;
            green.TabStop = true;
            green.Text = "Green";
            green.UseVisualStyleBackColor = true;
            green.CheckedChanged += fontcolor_CheckedChanged;
            // 
            // red
            // 
            red.AutoSize = true;
            red.ForeColor = Color.Red;
            red.Location = new Point(20, 25);
            red.Name = "red";
            red.Size = new Size(45, 19);
            red.TabIndex = 0;
            red.TabStop = true;
            red.Text = "Red";
            red.UseVisualStyleBackColor = true;
            red.CheckedChanged += fontcolor_CheckedChanged;
            // 
            // okbtn
            // 
            okbtn.BackColor = Color.IndianRed;
            okbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbtn.ForeColor = SystemColors.HighlightText;
            okbtn.Location = new Point(40, 194);
            okbtn.Name = "okbtn";
            okbtn.Size = new Size(238, 33);
            okbtn.TabIndex = 5;
            okbtn.Text = "OK";
            okbtn.UseVisualStyleBackColor = false;
            okbtn.Click += okbtn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(332, 233);
            Controls.Add(okbtn);
            Controls.Add(color);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(format);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Dialog";
            format.ResumeLayout(false);
            format.PerformLayout();
            color.ResumeLayout(false);
            color.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox format;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private GroupBox color;
        private RadioButton Blue;
        private RadioButton green;
        private RadioButton red;
        private CheckBox underlinebtn;
        private CheckBox italicbtn;
        private CheckBox boldbox;
        private Button okbtn;
    }
}