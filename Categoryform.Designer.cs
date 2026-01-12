namespace MyNote
{
    partial class Categoryform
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
            CategoryBox = new ComboBox();
            dataGridView = new DataGridView();
            SearchtextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // CategoryBox
            // 
            CategoryBox.Dock = DockStyle.Left;
            CategoryBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CategoryBox.FormattingEnabled = true;
            CategoryBox.Location = new Point(3, 3);
            CategoryBox.Name = "CategoryBox";
            CategoryBox.Size = new Size(116, 29);
            CategoryBox.TabIndex = 0;
            CategoryBox.SelectedIndexChanged += CategoryBox_SelectedIndexChanged;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Dock = DockStyle.Right;
            dataGridView.Location = new Point(146, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(487, 454);
            dataGridView.TabIndex = 1;
            dataGridView.CellMouseDoubleClick += dataGridView_CellMouseDoubleClick;
            // 
            // SearchtextBox
            // 
            SearchtextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SearchtextBox.Location = new Point(3, 75);
            SearchtextBox.Name = "SearchtextBox";
            SearchtextBox.PlaceholderText = "search";
            SearchtextBox.Size = new Size(116, 29);
            SearchtextBox.TabIndex = 2;
            SearchtextBox.TextChanged += SearchtextBox_TextChanged;
            // 
            // Categoryform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(643, 460);
            Controls.Add(SearchtextBox);
            Controls.Add(dataGridView);
            Controls.Add(CategoryBox);
            Name = "Categoryform";
            Padding = new Padding(3, 3, 10, 3);
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox CategoryBox;
        private DataGridView dataGridView;
        private TextBox SearchtextBox;
    }
}
