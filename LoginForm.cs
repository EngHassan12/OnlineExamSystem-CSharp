using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OnlineExamSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Hubi inaan sanduuqyada laga tagin iyagoo maran
            if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Fadlan geli Email-ka iyo Password-ka", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    // 2. Query-ga lagu soo saarayo User-ka saxda ah
                    // Waxaan isticmaalnay RTRIM si meelaha bannaanka ah ee Database-ka looga saaro
                    string query = "SELECT UserID, UserRole FROM Users WHERE RTRIM(Email)=@email AND RTRIM(Password)=@pass";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // .Trim() waxay ka saaraysaa meelaha bannaanka ah ee qofku ku qoro TextBox-ka
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // .Trim() halkan waxay hubinaysaa in "Student " ay noqoto "Student" si loogu barbardhigo koodhka
                        string role = dr["UserRole"].ToString().Trim();
                        int userId = Convert.ToInt32(dr["UserID"]);

                        if (role == "Teacher" || role == "Admin")
                        {
                            Dashboard dash = new Dashboard();
                            dash.Show();
                            this.Hide();
                        }
                        else if (role == "Student")
                        {
                            // --- QAYBTA MUHIIMKA AH (STUDENT) ---
                            try
                            {
                                // Waxaan u gudbinaynaa UserId si StudentDashboard u aqoonsado qofka soo galay
                                StudentDashboard stdDash = new StudentDashboard(userId);
                                stdDash.Show();
                                this.Hide();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Dashboard-ka Ardayga ayaa kici la' sababtaan:\n" + ex.Message,
                                    "Error Loading Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        // Haddii halkan la yimaado, macnaheedu waa Email-ka ama Password-ka ayaa khalad ah
                        MessageBox.Show("Email ama Password waa khalad!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad xidhiidh: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Waxaad halkan ku qori kartaa wax kasta oo aad rabto inuu dhaco marka Form-ku kaco
        }
    }
}