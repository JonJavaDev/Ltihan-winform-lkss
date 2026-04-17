using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // Tambahkan ini untuk SQL


namespace LAtihan_winform
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        // --- TAMPIL DATA LOG (JOIN DENGAN USER) ---
        private void TampilLogDenganJoin()
        {
            string queryInfoLog = "SELECT l.id_log, l.waktu, l.aktivitas, u.nama AS 'Nama Pengguna' FROM tbl_log l INNER JOIN tbl_user u ON l.id_user = u.id_user ORDER BY l.waktu DESC"; 
            using (var conn = Koneksi.GetKoneksi())
            {
                var adapter = new SqlDataAdapter(queryInfoLog, conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Tombol Logout: Kosongkan Sesi & Kembali ke Login
            UserSession.Nama = "";
            UserSession.TipeUser = "";

            FormLogin login = new FormLogin();
            login.FormClosed += (s, args) => Application.Exit();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TampilLogDenganJoin();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            TampilLogDenganJoin();

            // Filter otomatis saat tanggal diubah
            dateTimePicker1.ValueChanged += FilterLogByDate;
            dateTimePicker2.ValueChanged += FilterLogByDate;
        }

        // --- FITUR FILTER TANGGAL (TANPA LOAD DB BERKALI-KALI) ---
        public void FilterLogByDate(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is DataTable dt)
            {
                // Gunakan DataView RowFilter untuk menyaring baris Grid saja
                dt.DefaultView.RowFilter = $"waktu >= '{dateTimePicker1.Value:yyyy-MM-dd}' AND waktu <= '{dateTimePicker2.Value:yyyy-MM-dd 23:59:59}'";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormKelolaUser formKelolaUser = new FormKelolaUser();
            formKelolaUser.FormClosed += (s, args) => this.Close();
            formKelolaUser.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var next = new FormLaporan();
            next.FormClosed += (s, args) => this.Close();
            next.Show();
            this.Hide();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
