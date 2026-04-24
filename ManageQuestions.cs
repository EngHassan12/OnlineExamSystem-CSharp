using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class ManageQuestions : Form
    {
        public ManageQuestions()
        {
            InitializeComponent();
        }

        // 1. Marka Form-ku furmo
        private void ManageQuestions_Load(object sender, EventArgs e)
        {
            LoadExams();      // Buuxi ComboBox-ka imtixaannada
            LoadQuestions();  // Buuxi DataGridView-ga su'aalaha
        }

        // 2. Soo aqri Imtixaannada (Exams)
        private void LoadExams()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    string query = "SELECT ExamID, ExamTitle FROM Exams";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbExams.DataSource = dt;
                    cmbExams.DisplayMember = "ExamTitle";
                    cmbExams.ValueMember = "ExamID";
                    cmbExams.SelectedIndex = -1; // Ha dooran waxba bilowga
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad Exams: " + ex.Message);
                }
            }
        }

        // 3. Soo aqri Su'aalaha (Questions) si loogu arko DataGridView
        private void LoadQuestions()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    string query = @"SELECT Q.QuestionID, E.ExamTitle, Q.QuestionText, Q.CorrectAnswer 
                                     FROM Questions Q 
                                     JOIN Exams E ON Q.ExamID = E.ExamID";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvQuestions.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad soo aqrita su'aalaha: " + ex.Message);
                }
            }
        }

        // 4. Badhanka Save (Keydi Su'aasha)
        private void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            // Validation: Hubi inaan meelna ka bannaayn
            if (cmbExams.SelectedValue == null || string.IsNullOrEmpty(txtQuestionText.Text) || string.IsNullOrEmpty(cmbCorrectAnswer.Text))
            {
                MessageBox.Show("Fadlan buuxi meelaha bannaan!", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO Questions (ExamID, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer) 
                                     VALUES (@examID, @text, @a, @b, @c, @d, @correct)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@examID", cmbExams.SelectedValue);
                    cmd.Parameters.AddWithValue("@text", txtQuestionText.Text);
                    cmd.Parameters.AddWithValue("@a", txtOptionA.Text);
                    cmd.Parameters.AddWithValue("@b", txtOptionB.Text);
                    cmd.Parameters.AddWithValue("@c", txtOptionC.Text);
                    cmd.Parameters.AddWithValue("@d", txtOptionD.Text);
                    cmd.Parameters.AddWithValue("@correct", cmbCorrectAnswer.Text); // A, B, C, ama D

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Su'aasha si guul leh ayaa loo keydiyay!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();    // Nadiifi sanduugyada
                    LoadQuestions();  // Cusubaysii jadwalka (Grid)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad keydinta: " + ex.Message);
                }
            }
        }

        // 5. Nadiifi Sanduugyada (Clear)
        private void ClearFields()
        {
            txtQuestionText.Clear();
            txtOptionA.Clear();
            txtOptionB.Clear();
            txtOptionC.Clear();
            txtOptionD.Clear();
            cmbCorrectAnswer.SelectedIndex = -1;
            txtQuestionText.Focus();
        }
    }
}