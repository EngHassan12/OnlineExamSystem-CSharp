namespace OnlineExamSystem
{
    partial class ManageExams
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtExamName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.btnSaveExam = new System.Windows.Forms.Button();
            this.btnClearExam = new System.Windows.Forms.Button();
            this.dgvExams = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTotalMarks = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.MidnightBlue;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(168, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Exam_Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtExamName
            // 
            this.txtExamName.Location = new System.Drawing.Point(432, 42);
            this.txtExamName.MaximumSize = new System.Drawing.Size(300, 200);
            this.txtExamName.MinimumSize = new System.Drawing.Size(200, 45);
            this.txtExamName.Name = "txtExamName";
            this.txtExamName.Size = new System.Drawing.Size(300, 45);
            this.txtExamName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.MidnightBlue;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(168, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 39);
            this.label2.TabIndex = 0;
            this.label2.Text = "Text_Duration";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(432, 126);
            this.txtDuration.MaximumSize = new System.Drawing.Size(300, 200);
            this.txtDuration.MinimumSize = new System.Drawing.Size(200, 45);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(300, 45);
            this.txtDuration.TabIndex = 2;
            // 
            // btnSaveExam
            // 
            this.btnSaveExam.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSaveExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveExam.ForeColor = System.Drawing.Color.White;
            this.btnSaveExam.Location = new System.Drawing.Point(432, 266);
            this.btnSaveExam.Name = "btnSaveExam";
            this.btnSaveExam.Size = new System.Drawing.Size(129, 44);
            this.btnSaveExam.TabIndex = 2;
            this.btnSaveExam.Text = "Save Exam";
            this.btnSaveExam.UseVisualStyleBackColor = false;
            this.btnSaveExam.Click += new System.EventHandler(this.btnSaveExam_Click);
            // 
            // btnClearExam
            // 
            this.btnClearExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClearExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearExam.ForeColor = System.Drawing.Color.Black;
            this.btnClearExam.Location = new System.Drawing.Point(590, 266);
            this.btnClearExam.Name = "btnClearExam";
            this.btnClearExam.Size = new System.Drawing.Size(129, 44);
            this.btnClearExam.TabIndex = 2;
            this.btnClearExam.Text = "Clear";
            this.btnClearExam.UseVisualStyleBackColor = false;
            this.btnClearExam.Click += new System.EventHandler(this.btnClearExam_Click);
            // 
            // dgvExams
            // 
            this.dgvExams.BackgroundColor = System.Drawing.Color.White;
            this.dgvExams.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExams.Location = new System.Drawing.Point(1, 352);
            this.dgvExams.Name = "dgvExams";
            this.dgvExams.RowHeadersWidth = 62;
            this.dgvExams.RowTemplate.Height = 28;
            this.dgvExams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExams.Size = new System.Drawing.Size(927, 314);
            this.dgvExams.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.MidnightBlue;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(168, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(236, 39);
            this.label3.TabIndex = 0;
            this.label3.Text = "Total_marks";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtTotalMarks
            // 
            this.txtTotalMarks.Location = new System.Drawing.Point(432, 190);
            this.txtTotalMarks.MaximumSize = new System.Drawing.Size(300, 200);
            this.txtTotalMarks.MinimumSize = new System.Drawing.Size(200, 45);
            this.txtTotalMarks.Name = "txtTotalMarks";
            this.txtTotalMarks.Size = new System.Drawing.Size(300, 45);
            this.txtTotalMarks.TabIndex = 2;
            // 
            // ManageExams
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 665);
            this.Controls.Add(this.dgvExams);
            this.Controls.Add(this.btnClearExam);
            this.Controls.Add(this.btnSaveExam);
            this.Controls.Add(this.txtTotalMarks);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtExamName);
            this.Controls.Add(this.label1);
            this.Name = "ManageExams";
            this.Text = "ManageExams";
            this.Load += new System.EventHandler(this.ManageExams_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtExamName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.Button btnSaveExam;
        private System.Windows.Forms.Button btnClearExam;
        private System.Windows.Forms.DataGridView dgvExams;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTotalMarks;
    }
}