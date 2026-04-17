using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace LAtihan_winform
{
    public static class Koneksi
    {
        public static string Alamat = @"Data Source=.\SQLEXPRESS; Initial Catalog=LKS MART; Integrated Security=True";

        public static SqlConnection GetKoneksi()
        {
            return new SqlConnection (Alamat);
        }

        // Method generic yang bisa dipakai di SEMUA Form
        public static bool ExecuteQuery(string query, Dictionary<string, object> parameters = null, string msgSukses = null)
        {
            try
            {
                using (var conn = GetKoneksi())
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    cmd.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(msgSukses))
                {
                    MessageBox.Show(msgSukses);
                }

                return true; // Berhasil
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Gagal
            }
        }
    }
}
