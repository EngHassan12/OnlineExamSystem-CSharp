using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class ViewResults : Form
    {
        public ViewResults()
        {
            InitializeComponent();
        }

        // 1. Marka Form-ka la furo, natiijooyinka ha soo load gareeyo
        private void ViewResults_Load(object sender, EventArgs e)
        {
            LoadAllResults();
        }

        // 2. Shaqada soo xigashada xogta (Join Query)
        private void LoadAllResults()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    // Query-gan wuxuu isku xirayaa magaca ardayga, magaca imtixaanka iyo score-ka
                    string query = @"SELECT 
                    U.FullName AS [Student Name], 
                    E.ExamTitle AS [Exam Title], 
                    R.Score, 
                    R.PassStatus 
                 FROM Results R
                 JOIN StudentExams SE ON R.AttemptID = SE.AttemptID
                 JOIN Users U ON SE.UserID = U.UserID
                 JOIN Exams E ON SE.ExamID = E.ExamID";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Ku shub xogta DataGridView-gaaga
                    dgvResults.DataSource = dt;

                    // Si jadwalku u ekaado mid nidaamsan (Auto Resize)
                    dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad ayaa dhacday: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Haddii aad rabto badhan Refresh ah
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllResults();
        }

        private void dgvResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Halkan waxba uma baahnid hadda ilaa aad rabto inaad row gaar ah gujiso
        }
    }
}