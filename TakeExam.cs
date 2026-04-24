using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class TakeExam : Form
    {
        private int examID;
        private int studentID;
        private DataTable dtQuestions = new DataTable();
        private int currentIndex = 0;
        private int score = 0;

        public TakeExam(int examId, int userId)
        {
            InitializeComponent();
            this.examID = examId;
            this.studentID = userId;
        }

        private void TakeExam_Load(object sender, EventArgs e)
        {
            LoadQuestions();
            if (dtQuestions.Rows.Count > 0)
            {
                DisplayQuestion();
            }
            else
            {
                MessageBox.Show("Imtixaankan wax su'aalo ah kuma jiraan!", "Digniin");
                this.Close();
            }
        }

        private void LoadQuestions()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    string query = "SELECT * FROM Questions WHERE ExamID = @id";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@id", examID);
                    da.Fill(dtQuestions);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad soo rarista su'aalaha: " + ex.Message);
                }
            }
        }

        private void DisplayQuestion()
        {
            if (currentIndex < dtQuestions.Rows.Count)
            {
                DataRow row = dtQuestions.Rows[currentIndex];
                lblQuestionText.Text = (currentIndex + 1) + ". " + row["QuestionText"].ToString();
                rbOptionA.Text = row["OptionA"].ToString();
                rbOptionB.Text = row["OptionB"].ToString();
                rbOptionC.Text = row["OptionC"].ToString();
                rbOptionD.Text = row["OptionD"].ToString();

                rbOptionA.Checked = rbOptionB.Checked = rbOptionC.Checked = rbOptionD.Checked = false;
            }
            else
            {
                FinishExam();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!rbOptionA.Checked && !rbOptionB.Checked && !rbOptionC.Checked && !rbOptionD.Checked)
            {
                MessageBox.Show("Fadlan dooro jawaab ka hor intaanad gudbin!", "Ogeysiis");
                return;
            }

            CheckAnswer();
            currentIndex++;
            DisplayQuestion();
        }

        private void CheckAnswer()
        {
            string correctAnswer = dtQuestions.Rows[currentIndex]["CorrectAnswer"].ToString().Trim();
            string selectedAnswer = "";

            if (rbOptionA.Checked) selectedAnswer = "A";
            else if (rbOptionB.Checked) selectedAnswer = "B";
            else if (rbOptionC.Checked) selectedAnswer = "C";
            else if (rbOptionD.Checked) selectedAnswer = "D";

            if (selectedAnswer == correctAnswer)
            {
                score += 10;
            }
        }

        private void FinishExam()
        {
            // --- LOGIC-GA CUSUB: Boqolleyda (Percentage) ---
            int totalPossibleScore = dtQuestions.Rows.Count * 10; // Su'aal kasta waa 10 dhibic
            double percentage = ((double)score / totalPossibleScore) * 100;

            // Haddii uu keeno 50% iyo ka badan waa Pass
            string status = (percentage >= 50) ? "Pass" : "Fail";

            MessageBox.Show($"Imtixaankii waa dhamaaday!\nDhibcahaagu waa: {score} ({percentage}%)\nNatiijada: {status}", "Natiijo");

            SaveResult(status);

            foreach (Form f in Application.OpenForms)
            {
                if (f is StudentDashboard)
                {
                    f.Show();
                    break;
                }
            }
            this.Close();
        }

        private void SaveResult(string finalStatus)
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    // A. Diiwaangeli isku-dayga (Waxaan ku daray StartTime si error looga baxsado)
                    string queryAttempt = "INSERT INTO StudentExams (UserID, ExamID, Status, StartTime) OUTPUT INSERTED.AttemptID VALUES (@uid, @eid, 'Completed', GETDATE())";
                    SqlCommand cmd1 = new SqlCommand(queryAttempt, conn);
                    cmd1.Parameters.AddWithValue("@uid", studentID);
                    cmd1.Parameters.AddWithValue("@eid", examID);
                    int attemptID = Convert.ToInt32(cmd1.ExecuteScalar());

                    // B. Kaydi dhibcaha iyo heerka uu gaaray (Results)
                    string queryResult = "INSERT INTO Results (AttemptID, Score, PassStatus) VALUES (@aid, @score, @status)";
                    SqlCommand cmd2 = new SqlCommand(queryResult, conn);
                    cmd2.Parameters.AddWithValue("@aid", attemptID);
                    cmd2.Parameters.AddWithValue("@score", score);
                    cmd2.Parameters.AddWithValue("@status", finalStatus); // Halkan 'Pass' ama 'Fail' ayaa galaya

                    cmd2.ExecuteNonQuery();

                    MessageBox.Show("Natiijadaadii si sax ah ayaa loo kaydiyay.", "Successful");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad keydinta natiijada: " + ex.Message);
                }
            }
        }
    }
}