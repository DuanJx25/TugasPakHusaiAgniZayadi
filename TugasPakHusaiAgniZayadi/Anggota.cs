using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TugasPakHusaiAgniZayadi
{
    public partial class Anggota : Form
    {
        string koneksiString = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
        MySqlConnection koneksi = null;

        public Anggota()
        {
            InitializeComponent();
        }

        private void refreshData()
        {
            MySqlConnection con = new MySqlConnection(koneksiString);
            try
            {
                con.Open();
                string query = "SELECT * FROM anggota";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                DataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database MYSQL error : " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }
        private void Anggota_load(object sender, EventArgs e)
        {
            MessageBox.Show("Form load");
            refreshData();
        }

        private void txtIDAnggota_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblIDAnggota_Click(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string koneksiString = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
            MySqlConnection koneksi = null;

            string jk = rdLakilaki.Checked ? "Laki-laki" : "Perempuan";
            try
            {
                koneksi = new MySqlConnection(koneksiString);
                koneksi.Open();

                string query = "INSERT INTO anggota (id_anggota,nama,alamat,jenis_kelamin,tanggal_lahir,telepon,jurusan) " +
                    "VALUES (@id_anggota,@nama,@alamat,@jenis_kelamin,@tanggal_lahir,@telepon,@jurusan)";

                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("id_anggota", txtIDAnggota.Text);
            }
        }
    }
}
