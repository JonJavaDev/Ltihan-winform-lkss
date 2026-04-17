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
    public partial class FormGudang : Form
    {
        public FormGudang()
        {
            InitializeComponent();

            // TUGAS LKS: Event listener manual kalau blm diset di designer
            // textBoxCari.TextChanged += (s, e) => TampilGridJoin(textBoxCari.Text);
        }


    

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void FormGudang_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'lKS_MARTDataSet3.tbl_barang' table. You can move, or remove it, as needed.
            this.tbl_barangTableAdapter.Fill(this.lKS_MARTDataSet3.tbl_barang);

        }

        private void TampilGridJoin(string keyword = "")
        {
            // Ambil data, jika ada keyword cari berdasarkan awalan nama_barang
            string QueryInfoUser = keyword == "" 
                ? "SELECT * FROM tbl_barang" 
                : "SELECT * FROM tbl_barang WHERE nama_barang LIKE @k + '%'";

            using (SqlConnection conn = Koneksi.GetKoneksi())
            using (SqlCommand cmd = new SqlCommand(QueryInfoUser, conn))
            {
                if (keyword != "") cmd.Parameters.AddWithValue("@k", keyword);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        

        private void RunQuery(string query, string msg)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@id", idUserTerpilih },
                { "@kode_barang", textBox1.Text },
                { "@jumlah_barang", textBox2.Text },
                { "@nama_barang", textBox3.Text },
                { "@satuan", textBox4.Text },
                { "@expired_date", textBox5.Text },
                { "@harga_satuan", textBox6.Text }
            };

            if (Koneksi.ExecuteQuery(query, parameters, msg))
            {
                TampilGridJoin();
                ClearForm();
            }
        }

        private void Tambah_Click(object sender, EventArgs e) 
        {
            if (!Valid()) { MessageBox.Show("Isi semua data & pastikan Jumlah/Harga berupa Angka!"); return; }

            string query = "INSERT INTO tbl_barang (kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan) " +
                           "VALUES (@kode_barang, @nama_barang, @expired_date, @jumlah_barang, @satuan, @harga_satuan)";
            RunQuery(query, "Tersimpan!");
        }

        int idUserTerpilih = 0;

        bool Valid() 
        {
            if (textBox3.Text=="" || textBox4.Text=="" || textBox1.Text=="" || textBox2.Text=="" || textBox5.Text=="" || textBox6.Text=="") return false;
            // Validasi Angka
            if (!int.TryParse(textBox2.Text, out _) || !decimal.TryParse(textBox6.Text, out _)) return false;
            return true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                DataRowView drv = row.DataBoundItem as DataRowView;

                if (drv != null)
                {
                    idUserTerpilih = Convert.ToInt32(drv["id_barang"]);
                    textBox1.Text = drv["kode_barang"].ToString();
                    textBox2.Text = drv["jumlah_barang"].ToString();
                    textBox3.Text = drv["nama_barang"].ToString();
                    textBox4.Text = drv["satuan"].ToString();
                    textBox5.Text = drv["expired_date"].ToString();
                    textBox6.Text = drv["harga_satuan"].ToString();
                }
            }
        }

        private void ClearForm()
        {
            idUserTerpilih = 0;
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
            textBox4.Clear(); textBox5.Clear(); textBox6.Clear();
        }

        // --- METHOD BAWAAN DESIGNER (JANGAN DIHAPUS) ---
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (idUserTerpilih == 0 || !Valid()) { MessageBox.Show("Pilih data & isi semua form dgn angka!"); return; }

            if (MessageBox.Show("Yakin Edit?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "UPDATE tbl_barang SET kode_barang=@kode_barang, nama_barang=@nama_barang, " +
                               "expired_date=@expired_date, jumlah_barang=@jumlah_barang, satuan=@satuan, " +
                               "harga_satuan=@harga_satuan WHERE id_barang=@id";
                RunQuery(query, "Diupdate!");
            }
        }

        private void Hapus_Click(object sender, EventArgs e)
        {
            if (idUserTerpilih == 0) { MessageBox.Show("Pilih data!"); return; }

            if (MessageBox.Show("Yakin Hapus?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM tbl_barang WHERE id_barang=@id";
                RunQuery(query, "Dihapus!");
            }
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            // Tombol Logout: Kosongkan Sesi & Kembali ke Login
            UserSession.Nama = "";
            UserSession.TipeUser = "";

            var next = new FormLogin();
            next.FormClosed += (s, args) => this.Close();
            next.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearForm();
            TampilGridJoin();
        }
    }
}
