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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LAtihan_winform
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // === 1. VALIDASI SOAL LKS (Kosong -> Error) ===
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Username Atau Password harus ada isinya", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = Koneksi.GetKoneksi())
                using (var cmd = new SqlCommand("SELECT [nama], [tipe_user] FROM [tbl_user] WHERE [username]=@u AND [password]=@t", conn))
                {
                    cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", textBox2.Text.Trim());
                    conn.Open();

                    // === 2. CEK DATABASE ===
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Simpan sesi login (Nama & Hak Akses)
                            UserSession.Nama = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                            UserSession.TipeUser = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);

                            // === 3. ROUTING FORM SESUAI HAK AKSES ===
                            Form next = null;
                            switch (UserSession.TipeUser)
                            {
                                case "Admin": next = new FormAdmin(); break;
                                case "Kasir": next = new FormKasir(); break;
                                case "Gudang": next = new FormGudang(); break;
                                default:
                                    MessageBox.Show("Error User tidak terdaftar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                            }

                            // Event tutup aplikasi kalau form tujuan di close
                            next.FormClosed += (s, args) => Application.Exit();
                            next.Show();
                            this.Hide();
                        }
                        else
                        {
                            // === 4. PESAN SOAL LKS: SALAH USER / PASS ===
                            MessageBox.Show("Username atau Password yang Anda masukkan tidak sesuai!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error System", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
        }
    }

    public static class UserSession
    {
        public static string Nama { get; set; }
        public static string TipeUser { get; set; }
    }
}
