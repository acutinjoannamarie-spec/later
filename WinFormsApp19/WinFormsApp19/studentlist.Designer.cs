namespace WinFormsApp19
{
    partial class studentlist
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
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cbSection = new ComboBox();
            cbCourse = new ComboBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            txtFirstname = new TextBox();
            txtId = new TextBox();
            label7 = new Label();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnSave = new Button();
            btnSearch = new Button();
            txtMasterlist = new TextBox();
            label8 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.Location = new Point(596, 334);
            label6.Name = "label6";
            label6.Size = new Size(51, 28);
            label6.TabIndex = 23;
            label6.Text = "Age:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(571, 294);
            label5.Name = "label5";
            label5.Size = new Size(81, 28);
            label5.TabIndex = 22;
            label5.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F);
            label4.Location = new Point(576, 252);
            label4.Name = "label4";
            label4.Size = new Size(76, 28);
            label4.TabIndex = 21;
            label4.Text = "Course:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(545, 207);
            label3.Name = "label3";
            label3.Size = new Size(107, 28);
            label3.TabIndex = 20;
            label3.Text = "Last Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(537, 164);
            label2.Name = "label2";
            label2.Size = new Size(110, 28);
            label2.TabIndex = 19;
            label2.Text = "First Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(596, 67);
            label1.Name = "label1";
            label1.Size = new Size(309, 28);
            label1.TabIndex = 18;
            label1.Text = "UPDATE STUDENT INFORMATION";
            label1.Click += label1_Click;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 15F);
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(688, 286);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(257, 36);
            cbSection.TabIndex = 16;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 15F);
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(688, 244);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(257, 36);
            cbCourse.TabIndex = 15;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 15F);
            txtLastname.Location = new Point(688, 204);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(257, 34);
            txtLastname.TabIndex = 14;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 15F);
            txtAge.Location = new Point(688, 328);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(257, 34);
            txtAge.TabIndex = 13;
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 15F);
            txtFirstname.Location = new Point(688, 164);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(257, 34);
            txtFirstname.TabIndex = 12;
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 15F);
            txtId.Location = new Point(688, 124);
            txtId.Name = "txtId";
            txtId.Size = new Size(257, 34);
            txtId.TabIndex = 24;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15F);
            label7.Location = new Point(596, 124);
            label7.Name = "label7";
            label7.Size = new Size(35, 28);
            label7.TabIndex = 25;
            label7.Text = "ID:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ActiveBorder;
            btnDelete.Location = new Point(688, 427);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(257, 42);
            btnDelete.TabIndex = 26;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ControlLight;
            btnRefresh.Location = new Point(425, 64);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(127, 42);
            btnRefresh.TabIndex = 27;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveBorder;
            btnSave.Location = new Point(688, 379);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(257, 42);
            btnSave.TabIndex = 17;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlLight;
            btnSearch.Location = new Point(275, 110);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(127, 42);
            btnSearch.TabIndex = 28;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtMasterlist
            // 
            txtMasterlist.Font = new Font("Segoe UI", 15F);
            txtMasterlist.Location = new Point(12, 118);
            txtMasterlist.Name = "txtMasterlist";
            txtMasterlist.Size = new Size(257, 34);
            txtMasterlist.TabIndex = 29;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15F);
            label8.Location = new Point(12, 64);
            label8.Name = "label8";
            label8.Size = new Size(215, 28);
            label8.TabIndex = 30;
            label8.Text = "STUDENT MASTER LIST";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ControlDarkDark;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Location = new Point(12, 164);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.15674F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 49.84326F));
            tableLayoutPanel1.Size = new Size(506, 319);
            tableLayoutPanel1.TabIndex = 31;
            // 
            // studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1049, 520);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label8);
            Controls.Add(txtMasterlist);
            Controls.Add(btnSearch);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(label7);
            Controls.Add(txtId);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtLastname);
            Controls.Add(txtAge);
            Controls.Add(txtFirstname);
            Name = "studentlist";
            Text = "studentlist";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cbSection;
        private ComboBox cbCourse;
        private TextBox txtLastname;
        private TextBox txtAge;
        private TextBox txtFirstname;
        private TextBox txtId;
        private Label label7;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnSave;
        private Button btnSearch;
        private TextBox txtMasterlist;
        private Label label8;
        private TableLayoutPanel tableLayoutPanel1;
    }
}