using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class MyResults : Form
    {
        private int studentID;

        public MyResults(int userId)
        {
            InitializeComponent();
            this.studentID = userId;
        }

        private void MyResults_Load(object sender, EventArgs e)
        {
            LoadUserResults();
        }

        private void LoadUserResults()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    // Query-gan wuxuu soo xiriirnayaa Exams, StudentExams iyo Results
                    string query = @"SELECT E.ExamTitle AS [Imtixaanka], 
                        R.Score AS [Dhibcaha], 
                        R.PassStatus AS [Heerka], 
                        SE.StartTime AS [Taariikhda] -- Halkan ayaan u beddelnay StartTime
                 FROM Results R
                 JOIN StudentExams SE ON R.AttemptID = SE.AttemptID
                 JOIN Exams E ON SE.ExamID = E.ExamID
                 WHERE SE.UserID = @uid
                 ORDER BY SE.StartTime DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uid", studentID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Ku shub xogta DataGridView-ga
                    dgvMyResults.DataSource = dt;

                    // Qurxi DataGridView-ga (Optional)
                    dgvMyResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad: " + ex.Message);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}