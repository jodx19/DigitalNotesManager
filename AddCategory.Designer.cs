namespace Login
{
    partial class AddCategory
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
            AddCategorybtn = new Button();
            SuspendLayout();
            // 
            // AddCategorybtn
            // 
            AddCategorybtn.BackColor = Color.IndianRed;
            AddCategorybtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddCategorybtn.ForeColor = SystemColors.HighlightText;
            AddCategorybtn.Location = new Point(416, 69);
            AddCategorybtn.Margin = new Padding(3, 2, 3, 2);
            AddCategorybtn.Name = "AddCategorybtn";
            AddCategorybtn.Size = new Size(182, 32);
            AddCategorybtn.TabIndex = 1;
            AddCategorybtn.Text = "Add Category";
            AddCategorybtn.UseVisualStyleBackColor = false;
            AddCategorybtn.Click += AddCategorybtn_Click;
            // 
            // AddCategory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(610, 112);
            Controls.Add(AddCategorybtn);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AddCategory";
            Text = "AddCategory";
            ResumeLayout(false);
        }

        #endregion

        private NoteEditor.CategorySelector categorySelector1;
        private Button AddCategorybtn;
    }
}