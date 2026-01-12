namespace NoteEditor
{
    partial class AddTextForm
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
            textBox1 = new TextBox();
            OK = new Button();
            Cancle = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(23, 29);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(468, 23);
            textBox1.TabIndex = 0;
            // 
            // OK
            // 
            OK.BackColor = Color.IndianRed;
            OK.DialogResult = DialogResult.OK;
            OK.ForeColor = SystemColors.HighlightText;
            OK.Location = new Point(291, 65);
            OK.Margin = new Padding(3, 2, 3, 2);
            OK.Name = "OK";
            OK.Size = new Size(88, 29);
            OK.TabIndex = 1;
            OK.Text = "OK";
            OK.UseVisualStyleBackColor = false;
            // 
            // Cancle
            // 
            Cancle.BackColor = Color.IndianRed;
            Cancle.DialogResult = DialogResult.Cancel;
            Cancle.ForeColor = SystemColors.HighlightText;
            Cancle.Location = new Point(403, 65);
            Cancle.Margin = new Padding(3, 2, 3, 2);
            Cancle.Name = "Cancle";
            Cancle.Size = new Size(88, 29);
            Cancle.TabIndex = 2;
            Cancle.Text = "Cancle";
            Cancle.UseVisualStyleBackColor = false;
            // 
            // AddTextForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(495, 112);
            Controls.Add(Cancle);
            Controls.Add(OK);
            Controls.Add(textBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AddTextForm";
            Text = "AddTextForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button OK;
        private Button Cancle;
    }
}