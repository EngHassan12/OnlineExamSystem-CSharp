namespace OnlineExamSystem
{
    partial class MyResults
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
            this.dgvMyResults = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyResults)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMyResults
            // 
            this.dgvMyResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMyResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyResults.Location = new System.Drawing.Point(58, 28);
            this.dgvMyResults.Name = "dgvMyResults";
            this.dgvMyResults.RowHeadersWidth = 62;
            this.dgvMyResults.RowTemplate.Height = 28;
            this.dgvMyResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyResults.Size = new System.Drawing.Size(739, 297);
            this.dgvMyResults.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(610, 342);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(187, 53);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // MyResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(869, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvMyResults);
            this.Name = "MyResults";
            this.Text = "MyResults";
            this.Load += new System.EventHandler(this.MyResults_Load);
            this.Click += new System.EventHandler(this.btnClose_Click);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyResults)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMyResults;
        private System.Windows.Forms.Button btnClose;
    }
}