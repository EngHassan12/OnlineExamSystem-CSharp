using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class ManageExams : Form
    {
        public ManageExams()
        {
            InitializeComponent();
        }

        private void LoadExams()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Exams", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvExams.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad xogta Exams: " + ex.Message);
                }
            }
        }

        private void ManageExams_Load(object sender, EventArgs e)
        {
            LoadExams();
        }

        private void btnSaveExam_Click(object sender, EventArgs e)
        {
            // 1. Hubi inaan meel banaan laga tegin
            if (string.IsNullOrEmpty(txtExamName.Text) || string.IsNullOrEmpty(txtDuration.Text) || string.IsNullOrEmpty(txtTotalMarks.Text))
            {
                MessageBox.Show("Fadlan buuxi dhamaan meelaha banaan!", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hubi in dhibcuhu ay yihiin lambar, uuna u dhexeeyo 1 ilaa 100
            int totalMarks;
            if (!int.TryParse(txtTotalMarks.Text, out totalMarks) || totalMarks < 1 || totalMarks > 100)
            {
                MessageBox.Show("Dhibcaha guud (Total Marks) waa inay noqdaan lambar u dhexeeya 1 ilaa 100!",
                                "Cillad xogta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTotalMarks.Focus();
                return;
            }

            // 3. Hubi in Duration-ku yahay lambar sax ah
            int duration;
            if (!int.TryParse(txtDuration.Text, out duration))
            {
                MessageBox.Show("Fadlan Duration-ka u qor qaab daqiiqado ah (Lambar)!", "Cillad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    conn.Open();

                    // Query-ga cusub oo leh TotalMarks
                    string query = "INSERT INTO Exams (ExamTitle, DurationMinutes, TotalMarks) VALUES (@title, @duration, @marks)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@title", txtExamName.Text.Trim());
                    cmd.Parameters.AddWithValue("@duration", duration);
                    cmd.Parameters.AddWithValue("@marks", totalMarks);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Imtixaanka waa la keydiyay!", "Guul", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Nadiifi meelaha wax laga qoro
                    txtExamName.Clear();
                    txtDuration.Clear();
                    txtTotalMarks.Clear();

                    LoadExams();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad: " + ex.Message);
                }
            }
        }

        private void btnClearExam_Click(object sender, EventArgs e)
        {
            txtExamName.Clear();
            txtDuration.Clear();
            txtTotalMarks.Clear();
            txtExamName.Focus();
        }
    }
}