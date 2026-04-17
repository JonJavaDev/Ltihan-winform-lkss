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
    public partial class FormKasir : Form
    {
        private DataTable dtKeranjang = new DataTable();
        private string noTransaksi;
       
        // --- 1. SET UP AWAL ---
        public FormKasir()
        {
            InitializeComponent();

            // Buat kolom datatable keranjang dalam 1 baris loop
            string[] cols = { "id_barang", "kode_barang", "nama_barang", "harga_satuan", "qty", "total_harga" };
            Type[] types = { typeof(int), typeof(string), typeof(string), typeof(decimal), typeof(int), typeof(decimal) };
            for (int i = 0; i < cols.Length; i++) dtKeranjang.Columns.Add(cols[i], types[i]);

            dataGridView1.DataSource = dtKeranjang;
            noTransaksi = "TRX" + DateTime.Now.ToString("yyyyMMddHHmmss");

            // Event handler ringkas (Lambda)
            textBox2.TextChanged += (s, e) => CariPelanggan(); // Cari pelanggan otomatis
            textBox5.TextChanged += (s, e) => HitungTotal();   // Hitung total otomatis 
            Logout.Click += (s, e) => { 
                UserSession.Nama = "";     // Logout fungsi sesuai soal LKS
                UserSession.TipeUser = ""; // Hapus sesi yang berjalan
                var login = new FormLogin(); 
                login.FormClosed += (x, y) => Application.Exit(); 
                login.Show(); this.Hide(); 
            };
        }

        // --- 2. FITUR OTOMATIS ---
        private void CariPelanggan()
        {
            if (textBox2.Text.Length < 4) return;
            using (var k = Koneksi.GetKoneksi())
            using (var c = new SqlCommand("SELECT nama FROM tbl_pelanggan WHERE telepon = @hp", k))
            {
                c.Parameters.AddWithValue("@hp", textBox2.Text.Trim()); k.Open();
                textBox3.Text = c.ExecuteScalar()?.ToString() ?? ""; // Isi nama jika ketemu
            }
        }

        private void HitungTotal()
        {
            decimal.TryParse(textBox4.Text, out decimal h); 
            int.TryParse(textBox5.Text, out int q);
            textBox6.Text = (h * q).ToString("0"); // Kalikan harga dengan qty
        }

        // --- 3. FITUR KERANJANG ---
        private void Tambah_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox5.Text == "") return; // Validasi kosong

            // Cari barang via DB
            using (var k = Koneksi.GetKoneksi())
            using (var c = new SqlCommand("SELECT id_barang, kode_barang, nama_barang, harga_satuan FROM tbl_barang WHERE kode_barang=@k OR nama_barang=@k", k))
            {
                c.Parameters.AddWithValue("@k", textBox1.Text); k.Open();
                using (var r = c.ExecuteReader())
                {
                    if (r.Read() && int.TryParse(textBox5.Text, out int qty))
                    {
                        // Masukkan ke grid
                        dtKeranjang.Rows.Add(r["id_barang"], r["kode_barang"], r["nama_barang"], r["harga_satuan"], qty, Convert.ToDecimal(r["harga_satuan"]) * qty);
                        textBox1.Clear(); textBox4.Clear(); textBox5.Clear(); textBox6.Clear(); // Bersihkan input
                    }
                    else MessageBox.Show("Barang tidak ada / Qty Salah!");
                }
            }
        }

        private void Hapus_Click(object sender, EventArgs e)
        {
            // Hapus baris keranjang yang lagi di-klik
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        // --- 4. FITUR TRANSAKSI UTAMA ---
        private void Save_Click(object sender, EventArgs e)
        {
            if (dtKeranjang.Rows.Count == 0) return; // Jangan simpan kalau kosong

            try {
                using (var k = Koneksi.GetKoneksi()) {
                    k.Open();
                    using (var t = k.BeginTransaction()) { // Gunakan Transaction

                        // A. Urus Pelanggan (Insert kalau baru, Select kalau sudah ada)
                        var cmdP = new SqlCommand("IF NOT EXISTS (SELECT 1 FROM tbl_pelanggan WHERE telepon=@tl) INSERT INTO tbl_pelanggan(nama, telepon) VALUES(@nm, @tl); SELECT id_pelanggan FROM tbl_pelanggan WHERE telepon=@tl", k, t);
                        cmdP.Parameters.AddWithValue("@nm", textBox3.Text == "" ? "Umum" : textBox3.Text); 
                        cmdP.Parameters.AddWithValue("@tl", textBox2.Text == "" ? "0000" : textBox2.Text);
                        int idP = Convert.ToInt32(cmdP.ExecuteScalar());

                        // B. Urus Transaksi (Hitung total keranjang -> Insert transaksi)
                        decimal total = dtKeranjang.AsEnumerable().Sum(r => r.Field<decimal>("total_harga"));
                        var cmdT = new SqlCommand("INSERT INTO tbl_transaksi (no_transaksi, tgl_transaksi, total_bayar, id_user, id_pelanggan, Nama_kasir) VALUES (@no, GETDATE(), @tot, 1, @idp, @ksr)", k, t);
                        cmdT.Parameters.AddWithValue("@no", noTransaksi);
                        cmdT.Parameters.AddWithValue("@tot", total);
                        cmdT.Parameters.AddWithValue("@idp", idP);
                        cmdT.Parameters.AddWithValue("@ksr", UserSession.Nama ?? "Kasir LKS");
                        cmdT.ExecuteNonQuery();

                        // COMMIT = Akhiri transaksi dengan sukses
                        t.Commit();

                        // Cetak nota otomatis
                        CetakInvoice(total); 

                        // Reset UI
                        dtKeranjang.Clear();
                        noTransaksi = "TRX" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        textBox2.Clear(); textBox3.Clear();
                    }
                }
            } catch (Exception ex) { MessageBox.Show("Error LKS: " + ex.Message); }
        }

        private void Print_Click(object sender, EventArgs e)
        {
            if (dtKeranjang.Rows.Count == 0) return;
            decimal total = dtKeranjang.AsEnumerable().Sum(r => r.Field<decimal>("total_harga"));
            CetakInvoice(total);
        }

        // --- 5. CETAK STRUK SEDERHANA ---
        private void CetakInvoice(decimal totalBayar)
        {
            StringBuilder s = new StringBuilder();
            s.AppendLine("======== LKS MART ========");
            s.AppendLine($"No   : {noTransaksi}");
            s.AppendLine($"Tgl  : {DateTime.Now:dd-MM-yyyy HH:mm}");
            s.AppendLine($"Cust : {(textBox3.Text == "" ? "Umum" : textBox3.Text)}");
            s.AppendLine("--------------------------");

            foreach (DataRow r in dtKeranjang.Rows)
            {
                s.AppendLine($"{r["nama_barang"]} x{r["qty"]}");
                s.AppendLine($"   @{Convert.ToDecimal(r["harga_satuan"]):N0} \t Rp. {Convert.ToDecimal(r["total_harga"]):N0}");
            }
            s.AppendLine("--------------------------");
            s.AppendLine($"TOTAL: Rp. {totalBayar:N0}");
            s.AppendLine("==========================");

            MessageBox.Show(s.ToString(), "Struk Tersimpan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- 6. METHOD BAWAAN DESIGNER (JANGAN DIHAPUS) ---
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e) { }
    }
}

