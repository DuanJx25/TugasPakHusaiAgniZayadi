using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TugasPakHusaiAgniZayadi
{
    public partial class FormDataBuku : Form
    {
        public FormDataBuku()
        {
            InitializeComponent();
            this.Load += new EventHandler(FormDataBuku_Load); // panggil saat form dibuka
        }

        private void FormDataBuku_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Form Load");
            refreshData(); // tampilkan data saat form dibuka
        }

        private void refreshData()
        {
            string koneksi = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM data_buku ORDER BY id DESC";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBuku.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data: " + ex.Message);
                }
            }
        }

        private void btnSIMPAN_Click(object sender, EventArgs e)
        {
            string koneksi = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO data_buku (isbn, pengarang, judul_buku, penerbit, tahun_terbit) " +
                                   "VALUES (@isbn, @pengarang, @judul_buku, @penerbit, @tahun_terbit)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text);
                    cmd.Parameters.AddWithValue("@judul_buku", txtJudulBuku.Text);
                    cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                    cmd.Parameters.AddWithValue("@tahun_terbit", txtTahunTerbit.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Simpan berhasil!");
                    refreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menyimpan data: " + ex.Message);
                }
            }
        }

        private void btnHAPUS_Click(object sender, EventArgs e)
        {
          
        }

        private void btnTUTUP_Click(object sender, EventArgs e)
        {
            var pilihan = MessageBox.Show("Yakin ingin menutup form?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (pilihan == DialogResult.Yes)
            {
                Close();
            }
        }

        // Jika dibutuhkan, handler kosong ini bisa dihapus
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnHAPUS_Click_1(object sender, EventArgs e)
        {
            string isbn = dgvBuku.SelectedRows[0].Cells[1].Value.ToString();

            string koneksi = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
            using (MySqlConnection conn = new MySqlConnection(koneksi))
                try
                {
                    conn.Open();
                    string query = "Delete From data_buku where isbn =@isbn";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hapus berhasil!");
                    refreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message);
                }
            finally
                {
                    conn.Close();
                }
        }
    }
}
