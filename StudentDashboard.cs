using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlineExamSystem
{
    public partial class StudentDashboard : Form
    {
        private int currentStudentID;

        public StudentDashboard(int userId)
        {
            InitializeComponent();
            this.currentStudentID = userId;
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            LoadExams();
        }

        private void LoadExams()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    string query = "SELECT ExamID, ExamTitle FROM Exams";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    if (conn.State == ConnectionState.Closed) conn.Open();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        cmbExams.DataSource = dt;
                        cmbExams.DisplayMember = "ExamTitle";
                        cmbExams.ValueMember = "ExamID";
                        cmbExams.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad: " + ex.Message);
                }
            }
        }

        // Badhanka Imtixaanka Bilaabaya
        private void btnStartExam_Click(object sender, EventArgs e)
        {
            if (cmbExams.SelectedValue != null)
            {
                int selectedExamId = Convert.ToInt32(cmbExams.SelectedValue);

                // Halkan waxaan u gudbinaynaa ExamID iyo UserID-ga ardayga hadda furan
                TakeExam frm = new TakeExam(selectedExamId, currentStudentID);
                frm.Show();

                this.Hide(); // Qari Dashboard-ka inta imtixaanku socdo
            }
            else
            {
                MessageBox.Show("Fadlan dooro imtixaan marka hore!", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Badhanka Logout-ka
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Ma hubtaa inaad rabto inaad ka baxdo?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        // Haddii aad "X" ka xidho Form-ka, barnaamijka oo dhan ha istaago
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing && !this.Visible)
            {
                // Haddii uu qarsan yahay (Hidden) oo la xidho
            }
            else if (Application.OpenForms.Count <= 1)
            {
                Application.Exit();
            }
        }

        private void btnViewResults_Click(object sender, EventArgs e)
        {
            MyResults resForm = new MyResults(currentStudentID);
            resForm.ShowDialog(); // ShowDialog waxay ka dhigaysaa mid kore oo la xidhi karo
        }
    }
}