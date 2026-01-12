namespace Login
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            label1 = new Label();
            k = new Label();
            label3 = new Label();
            label4 = new Label();
            RegisterBtn = new Button();
            RegisterUsernameTxt = new TextBox();
            RegisterPasswordTxt = new TextBox();
            pictureBox1 = new PictureBox();
            BackToLoginBtn = new Button();
            RegisterUsernameLbl = new Label();
            RegisterPasswordLbl = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientInactiveCaption;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Salmon;
            label1.Location = new Point(270, 9);
            label1.Name = "label1";
            label1.Size = new Size(290, 30);
            label1.TabIndex = 0;
            label1.Text = "Create An Account  To DNM";
            // 
            // k
            // 
            k.AutoSize = true;
            k.BackColor = Color.FromArgb(241, 241, 241);
            k.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            k.Location = new Point(487, 68);
            k.Name = "k";
            k.Size = new Size(91, 21);
            k.TabIndex = 1;
            k.Text = "Username:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(241, 241, 241);
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(492, 151);
            label3.Name = "label3";
            label3.Size = new Size(86, 21);
            label3.TabIndex = 2;
            label3.Text = "Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Azure;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(503, 301);
            label4.Name = "label4";
            label4.Size = new Size(144, 21);
            label4.TabIndex = 3;
            label4.Text = "I have an account";
            // 
            // RegisterBtn
            // 
            RegisterBtn.BackColor = Color.IndianRed;
            RegisterBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            RegisterBtn.ForeColor = SystemColors.HighlightText;
            RegisterBtn.Location = new Point(606, 230);
            RegisterBtn.Margin = new Padding(3, 2, 3, 2);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(161, 39);
            RegisterBtn.TabIndex = 5;
            RegisterBtn.Text = "Register";
            RegisterBtn.UseVisualStyleBackColor = false;
            RegisterBtn.Click += button2_Click;
            // 
            // RegisterUsernameTxt
            // 
            RegisterUsernameTxt.Location = new Point(487, 109);
            RegisterUsernameTxt.Margin = new Padding(3, 2, 3, 2);
            RegisterUsernameTxt.Name = "RegisterUsernameTxt";
            RegisterUsernameTxt.Size = new Size(356, 23);
            RegisterUsernameTxt.TabIndex = 6;
            // 
            // RegisterPasswordTxt
            // 
            RegisterPasswordTxt.Location = new Point(487, 193);
            RegisterPasswordTxt.Margin = new Padding(3, 2, 3, 2);
            RegisterPasswordTxt.Name = "RegisterPasswordTxt";
            RegisterPasswordTxt.PasswordChar = '*';
            RegisterPasswordTxt.Size = new Size(356, 23);
            RegisterPasswordTxt.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.PeachPuff;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(52, 74);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(362, 269);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // BackToLoginBtn
            // 
            BackToLoginBtn.BackColor = Color.SandyBrown;
            BackToLoginBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BackToLoginBtn.ForeColor = SystemColors.ActiveCaptionText;
            BackToLoginBtn.Location = new Point(702, 297);
            BackToLoginBtn.Margin = new Padding(3, 2, 3, 2);
            BackToLoginBtn.Name = "BackToLoginBtn";
            BackToLoginBtn.Size = new Size(157, 29);
            BackToLoginBtn.TabIndex = 9;
            BackToLoginBtn.Text = "Back To Login";
            BackToLoginBtn.UseVisualStyleBackColor = false;
            BackToLoginBtn.Click += button1_Click;
            // 
            // RegisterUsernameLbl
            // 
            RegisterUsernameLbl.AutoSize = true;
            RegisterUsernameLbl.BackColor = SystemColors.ControlDarkDark;
            RegisterUsernameLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegisterUsernameLbl.ForeColor = Color.Red;
            RegisterUsernameLbl.Location = new Point(710, 74);
            RegisterUsernameLbl.Name = "RegisterUsernameLbl";
            RegisterUsernameLbl.Size = new Size(134, 15);
            RegisterUsernameLbl.TabIndex = 10;
            RegisterUsernameLbl.Text = "Please enter username";
            // 
            // RegisterPasswordLbl
            // 
            RegisterPasswordLbl.AutoSize = true;
            RegisterPasswordLbl.BackColor = SystemColors.ControlDarkDark;
            RegisterPasswordLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegisterPasswordLbl.ForeColor = Color.Red;
            RegisterPasswordLbl.Location = new Point(712, 157);
            RegisterPasswordLbl.Name = "RegisterPasswordLbl";
            RegisterPasswordLbl.Size = new Size(131, 15);
            RegisterPasswordLbl.TabIndex = 11;
            RegisterPasswordLbl.Text = "Please enter password";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(925, 368);
            Controls.Add(RegisterPasswordLbl);
            Controls.Add(RegisterUsernameLbl);
            Controls.Add(BackToLoginBtn);
            Controls.Add(pictureBox1);
            Controls.Add(RegisterPasswordTxt);
            Controls.Add(RegisterUsernameTxt);
            Controls.Add(RegisterBtn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(k);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label k;
        private Label label3;
        private Label label4;
        private Button RegisterBtn;
        private TextBox RegisterUsernameTxt;
        private TextBox RegisterPasswordTxt;
        private PictureBox pictureBox1;
        private Button BackToLoginBtn;
        private Label RegisterUsernameLbl;
        private Label RegisterPasswordLbl;
    }
}