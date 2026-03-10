namespace WinFormsApp19
{
    partial class register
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
            txtFirstname = new TextBox();
            txtAge = new TextBox();
            txtLastname = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 15F);
            txtFirstname.Location = new Point(327, 77);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(257, 34);
            txtFirstname.TabIndex = 0;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 15F);
            txtAge.Location = new Point(327, 241);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(257, 34);
            txtAge.TabIndex = 1;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 15F);
            txtLastname.Location = new Point(327, 117);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(257, 34);
            txtLastname.TabIndex = 2;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 15F);
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(327, 157);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(257, 36);
            cbCourse.TabIndex = 3;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 15F);
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(327, 199);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(257, 36);
            cbSection.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(327, 292);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(257, 42);
            btnSave.TabIndex = 5;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(235, 24);
            label1.Name = "label1";
            label1.Size = new Size(322, 28);
            label1.TabIndex = 6;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(176, 77);
            label2.Name = "label2";
            label2.Size = new Size(110, 28);
            label2.TabIndex = 7;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(184, 120);
            label3.Name = "label3";
            label3.Size = new Size(107, 28);
            label3.TabIndex = 8;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F);
            label4.Location = new Point(215, 165);
            label4.Name = "label4";
            label4.Size = new Size(76, 28);
            label4.TabIndex = 9;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(210, 207);
            label5.Name = "label5";
            label5.Size = new Size(81, 28);
            label5.TabIndex = 10;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.Location = new Point(235, 247);
            label6.Name = "label6";
            label6.Size = new Size(51, 28);
            label6.TabIndex = 11;
            label6.Text = "Age:";
            // 
            // register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Name = "register";
            Text = "register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstname;
        private TextBox txtAge;
        private TextBox txtLastname;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}