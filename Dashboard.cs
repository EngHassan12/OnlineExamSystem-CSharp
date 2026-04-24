using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            Form1 userForm = new Form1();
            userForm.Show();
        }

        private void btnExams_Click(object sender, EventArgs e)
        {
            ManageExams examForm = new ManageExams();
            examForm.Show();
        }

        private void btnManageQuestions_Click(object sender, EventArgs e)
        {
            ManageQuestions questionsForm = new ManageQuestions();
            questionsForm.Show();
        }

        // Kani waa badhankii Natiijada (View Results)
        private void btnViewResults_Click(object sender, EventArgs e)
        {
            ViewResults resForm = new ViewResults();
            resForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void Dashboard_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pnlMainContent_Paint(object sender, PaintEventArgs e) { }

    } // Class-ku halkan ayuu ku xidhmayaa
} // Namespace-ku halkan ayuu ku xidhmayaa