using System;
using System.Data.SqlClient; 

namespace OnlineExamSystem
{
    class DatabaseConnection
    {
        // Kani waa xadhigga isku xidhka (Connection String)
        public static string stringXidhiidhka = @"Data Source=DESKTOP-HCDOVPM\SQLEXPRESS;Initial Catalog=OnlineExamDB;Integrated Security=True";

        // Function-kan ayaa furaya xidhiidhka marka loo baahdo
        public static SqlConnection HelXidhiidh()
        {
            return new SqlConnection(stringXidhiidhka);
        }
    }
}