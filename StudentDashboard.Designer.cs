namespace OnlineExamSystem
{
    partial class StudentDashboard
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
            this.pnlStudentMain = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnStartExam = new System.Windows.Forms.Button();
            this.cmbExams = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnViewResults = new System.Windows.Forms.Button();
            this.pnlStudentMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlStudentMain
            // 
            this.pnlStudentMain.Controls.Add(this.btnViewResults);
            this.pnlStudentMain.Controls.Add(this.btnLogout);
            this.pnlStudentMain.Controls.Add(this.btnStartExam);
            this.pnlStudentMain.Controls.Add(this.cmbExams);
            this.pnlStudentMain.Controls.Add(this.label1);
            this.pnlStudentMain.Location = new System.Drawing.Point(12, 35);
            this.pnlStudentMain.Name = "pnlStudentMain";
            this.pnlStudentMain.Size = new System.Drawing.Size(883, 487);
            this.pnlStudentMain.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(645, 245);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(190, 63);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnStartExam
            // 
            this.btnStartExam.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnStartExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartExam.ForeColor = System.Drawing.Color.White;
            this.btnStartExam.Location = new System.Drawing.Point(257, 245);
            this.btnStartExam.Name = "btnStartExam";
            this.btnStartExam.Size = new System.Drawing.Size(190, 63);
            this.btnStartExam.TabIndex = 2;
            this.btnStartExam.Text = "Start Exam";
            this.btnStartExam.UseVisualStyleBackColor = false;
            this.btnStartExam.Click += new System.EventHandler(this.btnStartExam_Click);
            // 
            // cmbExams
            // 
            this.cmbExams.FormattingEnabled = true;
            this.cmbExams.Location = new System.Drawing.Point(257, 178);
            this.cmbExams.Name = "cmbExams";
            this.cmbExams.Size = new System.Drawing.Size(529, 28);
            this.cmbExams.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(415, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 79);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Exam";
            // 
            // btnViewResults
            // 
            this.btnViewResults.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnViewResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewResults.ForeColor = System.Drawing.Color.White;
            this.btnViewResults.Location = new System.Drawing.Point(453, 245);
            this.btnViewResults.Name = "btnViewResults";
            this.btnViewResults.Size = new System.Drawing.Size(186, 63);
            this.btnViewResults.TabIndex = 3;
            this.btnViewResults.Text = "My Results";
            this.btnViewResults.UseVisualStyleBackColor = false;
            this.btnViewResults.Click += new System.EventHandler(this.btnViewResults_Click);
            // 
            // StudentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 596);
            this.Controls.Add(this.pnlStudentMain);
            this.Name = "StudentDashboard";
            this.Text = "StudentDashboard";
            this.Load += new System.EventHandler(this.StudentDashboard_Load);
            this.Click += new System.EventHandler(this.btnStartExam_Click);
            this.pnlStudentMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlStudentMain;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStartExam;
        private System.Windows.Forms.ComboBox cmbExams;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnViewResults;
    }
}