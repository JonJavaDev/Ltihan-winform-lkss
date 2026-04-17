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
using System.Windows.Forms.DataVisualization.Charting;

namespace LAtihan_winform
{
    public partial class FormLaporan : Form
    {
        public FormLaporan()
        {
            InitializeComponent();
        }

        private void TampilGridJoin(DateTime startDate, DateTime endDate)
        {
            string queryInfoUser = @"
                        select 
                            L.id_transaksi,
                            L.no_transaksi,
                            L.tgl_transaksi,
                            L.Nama_KAsir,
                            L.total_bayar,
                            U.nama as 'Nama Kasir',
                            OI.nama_barang as 'Nama Barang',
                            LO.nama as 'Nama Pelanggan'
                         from tbl_transaksi L
                         left join tbl_user U on L.id_user = U.id_user
                         left join tbl_pelanggan LO on L.id_pelanggan = LO.id_pelanggan
                         left join tbl_barang OI on L.id_barang = OI.id_barang
                         where L.tgl_transaksi >= @startDate and L.tgl_transaksi < @endDate
                         order by L.tgl_transaksi desc";

            using (SqlConnection conn = Koneksi.GetKoneksi())
            {
                using (SqlCommand cmd = new SqlCommand(queryInfoUser, conn))
                {
                    cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = startDate.Date;
                    cmd.Parameters.Add("@endDate", SqlDbType.DateTime).Value = endDate.Date.AddDays(1);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Tidak ada data transaksi pada rentang tanggal tersebut.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dataGridView1.DataSource = dt;

                    chart1.DataSource = dt;
                    chart1.Series.Clear();

                    Series series = new Series("Transaksi");
                    series.ChartType = SeriesChartType.Column;

                    series.XValueMember = "tgl_transaksi";
                    series.YValueMembers = "total_bayar";

                    chart1.Series.Add(series);
                    chart1.DataBind();
                }
            }
        }
        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void Generate_Click(object sender, EventArgs e)
        {
            TampilGridJoin(dateTimePicker1.Value, dateTimePicker2.Value);
        }

        private void KelolaLaporan_Click(object sender, EventArgs e)
        {
            var next = new FormLaporan();
            next.FormClosed += (a, args) => this.Close();
            next.Close();
            this.Close();
        }

        private void LogActivity_Click(object sender, EventArgs e)
        {
            var next = new FormAdmin();
            next.FormClosed += (s, args) => this.Close();
            next.Show();
            this.Close();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            var next = new FormLogin();
            next.FormClosed += (s, srgs) => this.Close();
            next.Show();
            this.Hide();
            
        }

        private void KelolaUser_Click(object sender, EventArgs e)
        {
            var next = new FormKelolaUser();
            next.FormClosed += (s, srgs) => this.Close();
            next.Show();
            this.Hide();
        }
    }
}
