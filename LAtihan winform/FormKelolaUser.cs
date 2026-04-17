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

namespace LAtihan_winform
{
    public partial class FormKelolaUser : Form
    {
        public FormKelolaUser()
        {
            InitializeComponent();
        }

        private void FormKelolaUser_Load(object sender, EventArgs e)
        {
            TampilGridJoin();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Tombol Logout: Kosongkan Sesi & Kembali ke Login
            UserSession.Nama = "";
            UserSession.TipeUser = "";

            var next = new FormLogin();
            next.FormClosed += (s, args) => this.Close();
            next.Show();
            Hide();

        }
        private void TampilGridJoin(string keyword = "")
        {
            // Ambil data User, jika ada keyword cari berdasarkan nama
            string queryInfoUser = keyword == "" 
                ? "SELECT * FROM tbl_user"
                : "SELECT * FROM tbl_user WHERE nama LIKE @k + '%' OR username LIKE @k + '%'";

            using (SqlConnection conn = Koneksi.GetKoneksi())
            using (SqlCommand cmd = new SqlCommand(queryInfoUser, conn))
            {
                if (keyword != "") cmd.Parameters.AddWithValue("@k", keyword);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // TUGAS LKS: Event untuk TextBox Search (kalau kamu udah bikin TextBox-nya)
        private void TextBoxCari_TextChanged(object sender, EventArgs e)
        {
            // TampilGridJoin(TextBoxCari.Text); // Hubungkan textBox yang dipakai buat nyari
        }

        // Variabel penyimpan ID yang dipilih dari Grid
        int idUserTerpilih = 0;

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = this.dataGridView1.Rows[e.RowIndex];
                idUserTerpilih = Convert.ToInt32(r.Cells["id_user"].Value);
                comboBox1.Text = r.Cells["tipe_user"].Value.ToString();
                textBox4.Text  = r.Cells["nama"].Value.ToString();
                textBox1.Text  = r.Cells["telepon"].Value.ToString();
                textBox2.Text  = r.Cells["alamat"].Value.ToString();
                textBox5.Text  = r.Cells["username"].Value.ToString();
                textBox6.Text  = r.Cells["password"].Value.ToString();
            }
        }

        // Validasi Singkat: Mengecek apakah ada field yang kosong
        bool Valid() => textBox4.Text != "" && comboBox1.Text != "" && textBox1.Text != "" && textBox2.Text != "" && textBox5.Text != "" && textBox6.Text != "";

        // Fungsi pusat eksekusi Query (Insert/Update/Delete) agar menghemat baris kode
        private void RunQuery(string query, string msg)
        {
            var p = new Dictionary<string, object> {
                {"@id", idUserTerpilih}, {"@tipe", comboBox1.Text}, {"@nama", textBox4.Text},
                {"@alamat", textBox2.Text}, {"@telepon", textBox1.Text}, {"@username", textBox5.Text}, {"@password", textBox6.Text}
            };
            if (Koneksi.ExecuteQuery(query, p, msg)) {
                TampilGridJoin();
                ClearForm();
            }
        }

        // --- FITUR CRUD ---
        private void button7_Click(object sender, EventArgs e) // TAMBAH
        {
            if (!Valid()) { MessageBox.Show("Input tidak valid! Pastikan semua data terisi."); return; }
            RunQuery("INSERT INTO tbl_user (tipe_user, nama, alamat, telepon, username, password) VALUES (@tipe, @nama, @alamat, @telepon, @username, @password)", "Data User Ditambah!");
        }

        private void button6_Click(object sender, EventArgs e) // EDIT
        {
            if (idUserTerpilih == 0 || !Valid()) { MessageBox.Show("Pilih user & isi semua form!"); return; }
            if (MessageBox.Show("Yakin Edit Data User?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                RunQuery("UPDATE tbl_user SET tipe_user=@tipe, nama=@nama, alamat=@alamat, telepon=@telepon, username=@username, password=@password WHERE id_user=@id", "Data Diupdate!");
            }
        }

        private void button5_Click(object sender, EventArgs e) // HAPUS
        {
            if (idUserTerpilih == 0) { MessageBox.Show("Pilih user yang ingin dihapus!"); return; }
            if (MessageBox.Show("Yakin Hapus User?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                RunQuery("DELETE FROM tbl_user WHERE id_user=@id", "Data Dihapus!");
            }
        }

        private void ClearForm()
        {
            idUserTerpilih = 0;
            comboBox1.Text = "";
            textBox4.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        // Method kosong bawaan Designer disatukan
        private void textBox1_TextChanged(object sender, EventArgs e){} private void textBox4_TextChanged(object sender, EventArgs e){} private void textBox5_TextChanged(object sender, EventArgs e){} private void textBox6_TextChanged(object sender, EventArgs e){}

        private void button4_Click(object sender, EventArgs e) // RESET
        {
            ClearForm();
            TampilGridJoin();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
