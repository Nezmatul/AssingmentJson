namespace Module7JsonStudentRecords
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
            nudStudentId = new NumericUpDown();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtProgram = new TextBox();
            nudGpa = new NumericUpDown();
            btnAddStudent = new Button();
            btnSaveJson = new Button();
            btnLoadJson = new Button();
            btnClear = new Button();
            dgvStudents = new DataGridView();
            label1 = new Label();
            lblStatus = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudStudentId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGpa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // nudStudentId
            // 
            nudStudentId.Location = new Point(83, 12);
            nudStudentId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStudentId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudStudentId.Name = "nudStudentId";
            nudStudentId.Size = new Size(120, 23);
            nudStudentId.TabIndex = 0;
            nudStudentId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(83, 41);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(83, 70);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 2;
            // 
            // txtProgram
            // 
            txtProgram.Location = new Point(83, 99);
            txtProgram.Name = "txtProgram";
            txtProgram.Size = new Size(100, 23);
            txtProgram.TabIndex = 3;
            // 
            // nudGpa
            // 
            nudGpa.DecimalPlaces = 2;
            nudGpa.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudGpa.Location = new Point(83, 128);
            nudGpa.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudGpa.Name = "nudGpa";
            nudGpa.Size = new Size(120, 23);
            nudGpa.TabIndex = 4;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(12, 157);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(92, 23);
            btnAddStudent.TabIndex = 5;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            // 
            // btnSaveJson
            // 
            btnSaveJson.Location = new Point(12, 342);
            btnSaveJson.Name = "btnSaveJson";
            btnSaveJson.Size = new Size(75, 23);
            btnSaveJson.TabIndex = 6;
            btnSaveJson.Text = "Save Json";
            btnSaveJson.UseVisualStyleBackColor = true;
            // 
            // btnLoadJson
            // 
            btnLoadJson.Location = new Point(93, 342);
            btnLoadJson.Name = "btnLoadJson";
            btnLoadJson.Size = new Size(75, 23);
            btnLoadJson.TabIndex = 7;
            btnLoadJson.Text = "Load Json";
            btnLoadJson.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(174, 342);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear Display";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 186);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(565, 150);
            dgvStudents.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 368);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 10;
            label1.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(60, 368);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(45, 15);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Default";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 14);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 12;
            label2.Text = "Student ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 44);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 13;
            label3.Text = "First Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 73);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 14;
            label4.Text = "Last Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 102);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 15;
            label5.Text = "Program:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 130);
            label6.Name = "label6";
            label6.Size = new Size(32, 15);
            label6.TabIndex = 16;
            label6.Text = "GPA:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblStatus);
            Controls.Add(label1);
            Controls.Add(dgvStudents);
            Controls.Add(btnClear);
            Controls.Add(btnLoadJson);
            Controls.Add(btnSaveJson);
            Controls.Add(btnAddStudent);
            Controls.Add(nudGpa);
            Controls.Add(txtProgram);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(nudStudentId);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudStudentId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGpa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudStudentId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtProgram;
        private NumericUpDown nudGpa;
        private Button btnAddStudent;
        private Button btnSaveJson;
        private Button btnLoadJson;
        private Button btnClear;
        private DataGridView dgvStudents;
        private Label label1;
        private Label lblStatus;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
