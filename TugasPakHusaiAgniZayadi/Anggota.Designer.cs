namespace TugasPakHusaiAgniZayadi
{
    partial class Anggota
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblIDAnggota = new Label();
            lblnama = new Label();
            lblalamat = new Label();
            lbljeniskelamin = new Label();
            lbltanggallahir = new Label();
            lbltelepon = new Label();
            lbljurusan = new Label();
            btnSimpan = new Button();
            btnHapus = new Button();
            rdLakilaki = new RadioButton();
            rdPerempuan = new RadioButton();
            txtIDAnggota = new TextBox();
            txtnama = new TextBox();
            txtalamat = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            txttelepon = new TextBox();
            cmbjurusan = new ComboBox();
            btnKeluar = new Button();
            dataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // lblIDAnggota
            // 
            lblIDAnggota.AutoSize = true;
            lblIDAnggota.Location = new Point(149, 60);
            lblIDAnggota.Name = "lblIDAnggota";
            lblIDAnggota.Size = new Size(67, 15);
            lblIDAnggota.TabIndex = 0;
            lblIDAnggota.Text = "ID Anggota";
            lblIDAnggota.Click += lblIDAnggota_Click;
            // 
            // lblnama
            // 
            lblnama.AutoSize = true;
            lblnama.Location = new Point(179, 90);
            lblnama.Name = "lblnama";
            lblnama.Size = new Size(37, 15);
            lblnama.TabIndex = 1;
            lblnama.Text = "nama";
            // 
            // lblalamat
            // 
            lblalamat.AutoSize = true;
            lblalamat.Location = new Point(173, 122);
            lblalamat.Name = "lblalamat";
            lblalamat.Size = new Size(43, 15);
            lblalamat.TabIndex = 2;
            lblalamat.Text = "alamat";
            // 
            // lbljeniskelamin
            // 
            lbljeniskelamin.AutoSize = true;
            lbljeniskelamin.Location = new Point(140, 154);
            lbljeniskelamin.Name = "lbljeniskelamin";
            lbljeniskelamin.Size = new Size(76, 15);
            lbljeniskelamin.TabIndex = 3;
            lbljeniskelamin.Text = "jenis kelamin";
            // 
            // lbltanggallahir
            // 
            lbltanggallahir.AutoSize = true;
            lbltanggallahir.Location = new Point(143, 188);
            lbltanggallahir.Name = "lbltanggallahir";
            lbltanggallahir.Size = new Size(73, 15);
            lbltanggallahir.TabIndex = 4;
            lbltanggallahir.Text = "tanggal lahir";
            // 
            // lbltelepon
            // 
            lbltelepon.AutoSize = true;
            lbltelepon.Location = new Point(169, 215);
            lbltelepon.Name = "lbltelepon";
            lbltelepon.Size = new Size(47, 15);
            lbltelepon.TabIndex = 5;
            lbltelepon.Text = "telepon";
            // 
            // lbljurusan
            // 
            lbljurusan.AutoSize = true;
            lbljurusan.Location = new Point(170, 247);
            lbljurusan.Name = "lbljurusan";
            lbljurusan.Size = new Size(46, 15);
            lbljurusan.TabIndex = 6;
            lbljurusan.Text = "jurusan";
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(149, 302);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 7;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(236, 302);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(75, 23);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            // 
            // rdLakilaki
            // 
            rdLakilaki.AutoSize = true;
            rdLakilaki.Location = new Point(240, 154);
            rdLakilaki.Name = "rdLakilaki";
            rdLakilaki.Size = new Size(67, 19);
            rdLakilaki.TabIndex = 9;
            rdLakilaki.TabStop = true;
            rdLakilaki.Text = "Laki laki";
            rdLakilaki.UseVisualStyleBackColor = true;
            // 
            // rdPerempuan
            // 
            rdPerempuan.AutoSize = true;
            rdPerempuan.Location = new Point(309, 154);
            rdPerempuan.Name = "rdPerempuan";
            rdPerempuan.Size = new Size(86, 19);
            rdPerempuan.TabIndex = 10;
            rdPerempuan.TabStop = true;
            rdPerempuan.Text = "Perempuan";
            rdPerempuan.UseVisualStyleBackColor = true;
            // 
            // txtIDAnggota
            // 
            txtIDAnggota.Location = new Point(236, 57);
            txtIDAnggota.Name = "txtIDAnggota";
            txtIDAnggota.Size = new Size(152, 23);
            txtIDAnggota.TabIndex = 11;
            txtIDAnggota.TextChanged += txtIDAnggota_TextChanged;
            // 
            // txtnama
            // 
            txtnama.Location = new Point(236, 90);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(152, 23);
            txtnama.TabIndex = 12;
            // 
            // txtalamat
            // 
            txtalamat.Location = new Point(236, 119);
            txtalamat.Name = "txtalamat";
            txtalamat.Size = new Size(151, 23);
            txtalamat.TabIndex = 13;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(236, 186);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(159, 23);
            dateTimePicker1.TabIndex = 14;
            // 
            // txttelepon
            // 
            txttelepon.Location = new Point(237, 218);
            txttelepon.Name = "txttelepon";
            txttelepon.Size = new Size(158, 23);
            txttelepon.TabIndex = 15;
            // 
            // cmbjurusan
            // 
            cmbjurusan.FormattingEnabled = true;
            cmbjurusan.Items.AddRange(new object[] { "RPL", "TKJ", "MM", "DKV", "OTKP" });
            cmbjurusan.Location = new Point(237, 249);
            cmbjurusan.Name = "cmbjurusan";
            cmbjurusan.Size = new Size(158, 23);
            cmbjurusan.TabIndex = 16;
            // 
            // btnKeluar
            // 
            btnKeluar.Location = new Point(320, 302);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(75, 23);
            btnKeluar.TabIndex = 17;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = true;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 331);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(776, 238);
            dataGridView.TabIndex = 18;
            // 
            // Anggota
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 581);
            Controls.Add(dataGridView);
            Controls.Add(btnKeluar);
            Controls.Add(cmbjurusan);
            Controls.Add(txttelepon);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtalamat);
            Controls.Add(txtnama);
            Controls.Add(txtIDAnggota);
            Controls.Add(rdPerempuan);
            Controls.Add(rdLakilaki);
            Controls.Add(btnHapus);
            Controls.Add(btnSimpan);
            Controls.Add(lbljurusan);
            Controls.Add(lbltelepon);
            Controls.Add(lbltanggallahir);
            Controls.Add(lbljeniskelamin);
            Controls.Add(lblalamat);
            Controls.Add(lblnama);
            Controls.Add(lblIDAnggota);
            Name = "Anggota";
            Text = "Anggota";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIDAnggota;
        private Label lblnama;
        private Label lblalamat;
        private Label lbljeniskelamin;
        private Label lbltanggallahir;
        private Label lbltelepon;
        private Label lbljurusan;
        private Button btnSimpan;
        private Button btnHapus;
        private RadioButton rdLakilaki;
        private RadioButton rdPerempuan;
        private TextBox txtIDAnggota;
        private TextBox txtnama;
        private TextBox txtalamat;
        private DateTimePicker dateTimePicker1;
        private TextBox txttelepon;
        private ComboBox cmbjurusan;
        private Button btnKeluar;
        private DataGridView dataGridView;
    }
}