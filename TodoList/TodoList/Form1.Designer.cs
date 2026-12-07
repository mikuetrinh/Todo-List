namespace TodoList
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            tbSTT = new TextBox();
            tbTitle = new TextBox();
            tbDetail = new TextBox();
            dtpStartDate = new DateTimePicker();
            btnDelete = new Button();
            btnNew = new Button();
            dgvToDoList = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            Title = new DataGridViewTextBoxColumn();
            StartDate = new DataGridViewTextBoxColumn();
            Detail = new DataGridViewTextBoxColumn();
            Done = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvToDoList).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(346, 36);
            label1.Name = "label1";
            label1.Size = new Size(199, 50);
            label1.TabIndex = 0;
            label1.Text = "To-Do List";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 131);
            label2.Name = "label2";
            label2.Size = new Size(53, 32);
            label2.TabIndex = 1;
            label2.Text = "STT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 194);
            label3.Name = "label3";
            label3.Size = new Size(119, 32);
            label3.TabIndex = 2;
            label3.Text = "Start Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(456, 131);
            label4.Name = "label4";
            label4.Size = new Size(60, 32);
            label4.TabIndex = 3;
            label4.Text = "Title";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(456, 194);
            label5.Name = "label5";
            label5.Size = new Size(76, 32);
            label5.TabIndex = 4;
            label5.Text = "Detail";
            // 
            // tbSTT
            // 
            tbSTT.Location = new Point(176, 131);
            tbSTT.Name = "tbSTT";
            tbSTT.Size = new Size(235, 39);
            tbSTT.TabIndex = 5;
            tbSTT.TextChanged += textBox1_TextChanged;
            // 
            // tbTitle
            // 
            tbTitle.Location = new Point(585, 131);
            tbTitle.Name = "tbTitle";
            tbTitle.Size = new Size(249, 39);
            tbTitle.TabIndex = 6;
            // 
            // tbDetail
            // 
            tbDetail.Location = new Point(585, 194);
            tbDetail.Name = "tbDetail";
            tbDetail.Size = new Size(249, 39);
            tbDetail.TabIndex = 7;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(176, 194);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(235, 40);
            dtpStartDate.TabIndex = 8;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(515, 261);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(684, 261);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(150, 46);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            // 
            // dgvToDoList
            // 
            dgvToDoList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvToDoList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvToDoList.Columns.AddRange(new DataGridViewColumn[] { STT, Title, StartDate, Detail, Done });
            dgvToDoList.Location = new Point(33, 331);
            dgvToDoList.Name = "dgvToDoList";
            dgvToDoList.RowHeadersWidth = 82;
            dgvToDoList.Size = new Size(810, 518);
            dgvToDoList.TabIndex = 11;
            // 
            // STT
            // 
            STT.DataPropertyName = "STT";
            STT.HeaderText = "STT";
            STT.MinimumWidth = 10;
            STT.Name = "STT";
            // 
            // Title
            // 
            Title.DataPropertyName = "Title";
            Title.HeaderText = "Title";
            Title.MinimumWidth = 10;
            Title.Name = "Title";
            // 
            // StartDate
            // 
            StartDate.DataPropertyName = "StartDate";
            StartDate.HeaderText = "Start Date";
            StartDate.MinimumWidth = 10;
            StartDate.Name = "StartDate";
            // 
            // Detail
            // 
            Detail.DataPropertyName = "Detail";
            Detail.HeaderText = "Detail";
            Detail.MinimumWidth = 10;
            Detail.Name = "Detail";
            // 
            // Done
            // 
            Done.DataPropertyName = "Done";
            Done.HeaderText = "Done";
            Done.MinimumWidth = 10;
            Done.Name = "Done";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 905);
            Controls.Add(dgvToDoList);
            Controls.Add(btnNew);
            Controls.Add(btnDelete);
            Controls.Add(dtpStartDate);
            Controls.Add(tbDetail);
            Controls.Add(tbTitle);
            Controls.Add(tbSTT);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvToDoList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox tbSTT;
        private TextBox tbTitle;
        private TextBox tbDetail;
        private DateTimePicker dtpStartDate;
        private Button btnDelete;
        private Button btnNew;
        private DataGridView dgvToDoList;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn Title;
        private DataGridViewTextBoxColumn StartDate;
        private DataGridViewTextBoxColumn Detail;
        private DataGridViewCheckBoxColumn Done;
    }
}
