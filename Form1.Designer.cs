namespace Assignment4_Dobrynin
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
            dataGridViewAll = new DataGridView();
            ColumnID = new DataGridViewTextBoxColumn();
            ColumnDate = new DataGridViewTextBoxColumn();
            ColumnKM = new DataGridViewTextBoxColumn();
            ColumnActivity = new DataGridViewTextBoxColumn();
            ColumnMaterials = new DataGridViewTextBoxColumn();
            ColumnCompany = new DataGridViewTextBoxColumn();
            ColumnCompanyPhone = new DataGridViewTextBoxColumn();
            ColumnCompanyEmail = new DataGridViewTextBoxColumn();
            ColumnNextRegVisit = new DataGridViewTextBoxColumn();
            ColumnComments = new DataGridViewTextBoxColumn();
            label1 = new Label();
            textBoxID = new TextBox();
            label2 = new Label();
            textBoxKM = new TextBox();
            label3 = new Label();
            textBoxActivity = new TextBox();
            label4 = new Label();
            textBoxMaterials = new TextBox();
            label5 = new Label();
            textBoxCompany = new TextBox();
            label6 = new Label();
            textBoxCompanyPhone = new TextBox();
            label7 = new Label();
            textBoxCompanyEmail = new TextBox();
            label8 = new Label();
            textBoxNextRegVisit = new TextBox();
            label9 = new Label();
            buttonSave = new Button();
            buttonNew = new Button();
            textBoxComments = new TextBox();
            label10 = new Label();
            buttonDelete = new Button();
            dateTimePicker1 = new DateTimePicker();
            comboBoxFilter = new ComboBox();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAll).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAll
            // 
            dataGridViewAll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAll.Columns.AddRange(new DataGridViewColumn[] { ColumnID, ColumnDate, ColumnKM, ColumnActivity, ColumnMaterials, ColumnCompany, ColumnCompanyPhone, ColumnCompanyEmail, ColumnNextRegVisit, ColumnComments });
            dataGridViewAll.Location = new Point(88, 65);
            dataGridViewAll.Name = "dataGridViewAll";
            dataGridViewAll.RowHeadersWidth = 51;
            dataGridViewAll.Size = new Size(1303, 357);
            dataGridViewAll.TabIndex = 0;
            dataGridViewAll.RowEnter += dataGridViewAll_RowEnter;
            // 
            // ColumnID
            // 
            ColumnID.HeaderText = "ID";
            ColumnID.MinimumWidth = 6;
            ColumnID.Name = "ColumnID";
            ColumnID.ReadOnly = true;
            ColumnID.Width = 125;
            // 
            // ColumnDate
            // 
            ColumnDate.HeaderText = "Date";
            ColumnDate.MinimumWidth = 6;
            ColumnDate.Name = "ColumnDate";
            ColumnDate.ReadOnly = true;
            ColumnDate.Width = 125;
            // 
            // ColumnKM
            // 
            ColumnKM.HeaderText = "Kilometrage";
            ColumnKM.MinimumWidth = 6;
            ColumnKM.Name = "ColumnKM";
            ColumnKM.ReadOnly = true;
            ColumnKM.Width = 125;
            // 
            // ColumnActivity
            // 
            ColumnActivity.HeaderText = "Activity";
            ColumnActivity.MinimumWidth = 6;
            ColumnActivity.Name = "ColumnActivity";
            ColumnActivity.ReadOnly = true;
            ColumnActivity.Width = 125;
            // 
            // ColumnMaterials
            // 
            ColumnMaterials.HeaderText = "Materials";
            ColumnMaterials.MinimumWidth = 6;
            ColumnMaterials.Name = "ColumnMaterials";
            ColumnMaterials.ReadOnly = true;
            ColumnMaterials.Width = 125;
            // 
            // ColumnCompany
            // 
            ColumnCompany.HeaderText = "Company";
            ColumnCompany.MinimumWidth = 6;
            ColumnCompany.Name = "ColumnCompany";
            ColumnCompany.ReadOnly = true;
            ColumnCompany.Width = 125;
            // 
            // ColumnCompanyPhone
            // 
            ColumnCompanyPhone.HeaderText = "Company phone";
            ColumnCompanyPhone.MinimumWidth = 6;
            ColumnCompanyPhone.Name = "ColumnCompanyPhone";
            ColumnCompanyPhone.ReadOnly = true;
            ColumnCompanyPhone.Width = 125;
            // 
            // ColumnCompanyEmail
            // 
            ColumnCompanyEmail.HeaderText = "Company Email";
            ColumnCompanyEmail.MinimumWidth = 6;
            ColumnCompanyEmail.Name = "ColumnCompanyEmail";
            ColumnCompanyEmail.ReadOnly = true;
            ColumnCompanyEmail.Width = 125;
            // 
            // ColumnNextRegVisit
            // 
            ColumnNextRegVisit.HeaderText = "Next regular visit";
            ColumnNextRegVisit.MinimumWidth = 6;
            ColumnNextRegVisit.Name = "ColumnNextRegVisit";
            ColumnNextRegVisit.ReadOnly = true;
            ColumnNextRegVisit.Width = 125;
            // 
            // ColumnComments
            // 
            ColumnComments.HeaderText = "Comments";
            ColumnComments.MinimumWidth = 6;
            ColumnComments.Name = "ColumnComments";
            ColumnComments.ReadOnly = true;
            ColumnComments.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 483);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 1;
            label1.Text = "ID";
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(118, 480);
            textBoxID.Name = "textBoxID";
            textBoxID.ReadOnly = true;
            textBoxID.Size = new Size(46, 27);
            textBoxID.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 531);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 3;
            label2.Text = "Date";
            // 
            // textBoxKM
            // 
            textBoxKM.Location = new Point(118, 576);
            textBoxKM.Name = "textBoxKM";
            textBoxKM.Size = new Size(125, 27);
            textBoxKM.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 579);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 5;
            label3.Text = "Kilometrage";
            // 
            // textBoxActivity
            // 
            textBoxActivity.Location = new Point(118, 702);
            textBoxActivity.Name = "textBoxActivity";
            textBoxActivity.Size = new Size(929, 27);
            textBoxActivity.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 705);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 7;
            label4.Text = "Activity";
            // 
            // textBoxMaterials
            // 
            textBoxMaterials.Location = new Point(118, 754);
            textBoxMaterials.Name = "textBoxMaterials";
            textBoxMaterials.Size = new Size(929, 27);
            textBoxMaterials.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 757);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 9;
            label5.Text = "Materials";
            // 
            // textBoxCompany
            // 
            textBoxCompany.Location = new Point(633, 462);
            textBoxCompany.Name = "textBoxCompany";
            textBoxCompany.Size = new Size(197, 27);
            textBoxCompany.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(555, 465);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 11;
            label6.Text = "Company";
            // 
            // textBoxCompanyPhone
            // 
            textBoxCompanyPhone.Location = new Point(633, 510);
            textBoxCompanyPhone.Name = "textBoxCompanyPhone";
            textBoxCompanyPhone.Size = new Size(125, 27);
            textBoxCompanyPhone.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(509, 513);
            label7.Name = "label7";
            label7.Size = new Size(118, 20);
            label7.TabIndex = 13;
            label7.Text = "Company phone";
            // 
            // textBoxCompanyEmail
            // 
            textBoxCompanyEmail.Location = new Point(633, 562);
            textBoxCompanyEmail.Name = "textBoxCompanyEmail";
            textBoxCompanyEmail.Size = new Size(197, 27);
            textBoxCompanyEmail.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(514, 565);
            label8.Name = "label8";
            label8.Size = new Size(113, 20);
            label8.TabIndex = 15;
            label8.Text = "Company Email";
            // 
            // textBoxNextRegVisit
            // 
            textBoxNextRegVisit.Location = new Point(633, 613);
            textBoxNextRegVisit.Name = "textBoxNextRegVisit";
            textBoxNextRegVisit.Size = new Size(125, 27);
            textBoxNextRegVisit.TabIndex = 18;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(472, 616);
            label9.Name = "label9";
            label9.Size = new Size(155, 20);
            label9.TabIndex = 17;
            label9.Text = "Next regular visit (km)";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(910, 534);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(137, 51);
            buttonSave.TabIndex = 19;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonNew
            // 
            buttonNew.Location = new Point(910, 451);
            buttonNew.Name = "buttonNew";
            buttonNew.Size = new Size(137, 48);
            buttonNew.TabIndex = 20;
            buttonNew.Text = "New";
            buttonNew.UseVisualStyleBackColor = true;
            buttonNew.Click += buttonNew_Click;
            // 
            // textBoxComments
            // 
            textBoxComments.Location = new Point(118, 807);
            textBoxComments.Name = "textBoxComments";
            textBoxComments.Size = new Size(929, 27);
            textBoxComments.TabIndex = 22;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(32, 814);
            label10.Name = "label10";
            label10.Size = new Size(80, 20);
            label10.TabIndex = 21;
            label10.Text = "Comments";
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(910, 616);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(137, 51);
            buttonDelete.TabIndex = 23;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd.MM.yyyy";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(118, 531);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(125, 27);
            dateTimePicker1.TabIndex = 24;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Location = new Point(1265, 12);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(151, 28);
            comboBoxFilter.TabIndex = 25;
            comboBoxFilter.TextChanged += comboBoxFilter_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1194, 15);
            label11.Name = "label11";
            label11.Size = new Size(65, 20);
            label11.TabIndex = 26;
            label11.Text = "Filter by:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1476, 863);
            Controls.Add(label11);
            Controls.Add(comboBoxFilter);
            Controls.Add(dateTimePicker1);
            Controls.Add(buttonDelete);
            Controls.Add(textBoxComments);
            Controls.Add(label10);
            Controls.Add(buttonNew);
            Controls.Add(buttonSave);
            Controls.Add(textBoxNextRegVisit);
            Controls.Add(label9);
            Controls.Add(textBoxCompanyEmail);
            Controls.Add(label8);
            Controls.Add(textBoxCompanyPhone);
            Controls.Add(label7);
            Controls.Add(textBoxCompany);
            Controls.Add(label6);
            Controls.Add(textBoxMaterials);
            Controls.Add(label5);
            Controls.Add(textBoxActivity);
            Controls.Add(label4);
            Controls.Add(textBoxKM);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBoxID);
            Controls.Add(label1);
            Controls.Add(dataGridViewAll);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAll).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewAll;
        private DataGridViewTextBoxColumn ColumnID;
        private DataGridViewTextBoxColumn ColumnDate;
        private DataGridViewTextBoxColumn ColumnKM;
        private DataGridViewTextBoxColumn ColumnActivity;
        private DataGridViewTextBoxColumn ColumnMaterials;
        private DataGridViewTextBoxColumn ColumnCompany;
        private DataGridViewTextBoxColumn ColumnCompanyPhone;
        private DataGridViewTextBoxColumn ColumnCompanyEmail;
        private DataGridViewTextBoxColumn ColumnNextRegVisit;
        private DataGridViewTextBoxColumn ColumnComments;
        private Label label1;
        private TextBox textBoxID;
        private Label label2;
        private TextBox textBoxKM;
        private Label label3;
        private TextBox textBoxActivity;
        private Label label4;
        private TextBox textBoxMaterials;
        private Label label5;
        private TextBox textBoxCompany;
        private Label label6;
        private TextBox textBoxCompanyPhone;
        private Label label7;
        private TextBox textBoxCompanyEmail;
        private Label label8;
        private TextBox textBoxNextRegVisit;
        private Label label9;
        private Button buttonSave;
        private Button buttonNew;
        private TextBox textBoxComments;
        private Label label10;
        private Button buttonDelete;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBoxFilter;
        private Label label11;
    }
}
