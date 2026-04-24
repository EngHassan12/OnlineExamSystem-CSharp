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
using System.Text.RegularExpressions; // 1. Tani waa muhiim si Regex u shaqeeyo

namespace OnlineExamSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    string query = "SELECT UserID, FullName, Email, UserRole FROM Users";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad ayaa dhacday xilli xogta la soo aqrinayay: " + ex.Message);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // --- QAYBTA HUBINTA EMAIL-KA (VALIDATION) ---
            string email = txtEmail.Text.Trim();

            // Regex pattern-kani wuxuu hubinayaa inuu jiro @ iyo dhibic (.)
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Fadlan geli Email sax ah (Tusaale: qof@gmail.com). Waa inuu leeyahay @ iyo dhibic.",
                                "Email Khalad ah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus(); // Cursor-ka ku celi sanduuqa email-ka
                return; // Jooji koodhka, ha u gudbin database-ka
            }

            // --- QAYBTA KAYDINTA DATABASE-KA ---
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Users (FullName, Email, Password, UserRole) VALUES (@name, @email, @pass, @role)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", email); // Email-ka la hubiyay
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Guul! Xogta User-ka waa la keydiyay.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Nadiifi sanduuqyada
                    txtFullName.Clear();
                    txtEmail.Clear();
                    txtPassword.Clear();
                    cmbRole.SelectedIndex = -1;

                    LoadData(); // Cusubaysii DataGridView-ga
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad ayaa dhacday: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            txtFullName.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseConnection.HelXidhiidh())
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Xidhiidhku waa guulaystay!");
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cillad: " + ex.Message);
                }
            }
        }
    }
}