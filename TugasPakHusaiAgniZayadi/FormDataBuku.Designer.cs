namespace TugasPakHusaiAgniZayadi
{
    partial class FormDataBuku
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
            lblBuku = new Label();
            lblISBN = new Label();
            lblPengarang = new Label();
            lblJudulBuku = new Label();
            lblPenerbit = new Label();
            lblTahunTerbit = new Label();
            btnSIMPAN = new Button();
            btnTUTUP = new Button();
            txtISBN = new TextBox();
            txtPengarang = new TextBox();
            txtJudulBuku = new TextBox();
            txtPenerbit = new TextBox();
            txtTahunTerbit = new TextBox();
            dgvBuku = new DataGridView();
            btnHAPUS = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).BeginInit();
            SuspendLayout();
            // 
            // lblBuku
            // 
            lblBuku.AutoSize = true;
            lblBuku.Location = new Point(349, 19);
            lblBuku.Name = "lblBuku";
            lblBuku.Size = new Size(34, 15);
            lblBuku.TabIndex = 0;
            lblBuku.Text = "Buku";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(180, 72);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(32, 15);
            lblISBN.TabIndex = 2;
            lblISBN.Text = "ISBN";
            // 
            // lblPengarang
            // 
            lblPengarang.AutoSize = true;
            lblPengarang.Location = new Point(180, 104);
            lblPengarang.Name = "lblPengarang";
            lblPengarang.Size = new Size(64, 15);
            lblPengarang.TabIndex = 3;
            lblPengarang.Text = "Pengarang";
            // 
            // lblJudulBuku
            // 
            lblJudulBuku.AutoSize = true;
            lblJudulBuku.Location = new Point(180, 138);
            lblJudulBuku.Name = "lblJudulBuku";
            lblJudulBuku.Size = new Size(65, 15);
            lblJudulBuku.TabIndex = 4;
            lblJudulBuku.Text = "Judul Buku";
            // 
            // lblPenerbit
            // 
            lblPenerbit.AutoSize = true;
            lblPenerbit.Location = new Point(180, 167);
            lblPenerbit.Name = "lblPenerbit";
            lblPenerbit.Size = new Size(51, 15);
            lblPenerbit.TabIndex = 5;
            lblPenerbit.Text = "Penerbit";
            // 
            // lblTahunTerbit
            // 
            lblTahunTerbit.AutoSize = true;
            lblTahunTerbit.Location = new Point(180, 196);
            lblTahunTerbit.Name = "lblTahunTerbit";
            lblTahunTerbit.Size = new Size(71, 15);
            lblTahunTerbit.TabIndex = 6;
            lblTahunTerbit.Text = "Tahun Terbit";
            // 
            // btnSIMPAN
            // 
            btnSIMPAN.Location = new Point(241, 242);
            btnSIMPAN.Name = "btnSIMPAN";
            btnSIMPAN.Size = new Size(75, 23);
            btnSIMPAN.TabIndex = 7;
            btnSIMPAN.Text = "SIMPAN";
            btnSIMPAN.UseVisualStyleBackColor = true;
            btnSIMPAN.Click += btnSIMPAN_Click;
            // 
            // btnTUTUP
            // 
            btnTUTUP.Location = new Point(437, 242);
            btnTUTUP.Name = "btnTUTUP";
            btnTUTUP.Size = new Size(75, 23);
            btnTUTUP.TabIndex = 8;
            btnTUTUP.Text = "TUTUP";
            btnTUTUP.UseVisualStyleBackColor = true;
            btnTUTUP.Click += btnTUTUP_Click;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(327, 72);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(100, 23);
            txtISBN.TabIndex = 9;
            // 
            // txtPengarang
            // 
            txtPengarang.Location = new Point(327, 101);
            txtPengarang.Name = "txtPengarang";
            txtPengarang.Size = new Size(100, 23);
            txtPengarang.TabIndex = 10;
            // 
            // txtJudulBuku
            // 
            txtJudulBuku.Location = new Point(327, 130);
            txtJudulBuku.Name = "txtJudulBuku";
            txtJudulBuku.Size = new Size(100, 23);
            txtJudulBuku.TabIndex = 11;
            // 
            // txtPenerbit
            // 
            txtPenerbit.Location = new Point(327, 159);
            txtPenerbit.Name = "txtPenerbit";
            txtPenerbit.Size = new Size(100, 23);
            txtPenerbit.TabIndex = 12;
            // 
            // txtTahunTerbit
            // 
            txtTahunTerbit.Location = new Point(327, 188);
            txtTahunTerbit.Name = "txtTahunTerbit";
            txtTahunTerbit.Size = new Size(100, 23);
            txtTahunTerbit.TabIndex = 13;
            // 
            // dgvBuku
            // 
            dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuku.Location = new Point(27, 293);
            dgvBuku.Name = "dgvBuku";
            dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuku.Size = new Size(641, 168);
            dgvBuku.TabIndex = 14;
            dgvBuku.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnHAPUS
            // 
            btnHAPUS.Location = new Point(339, 243);
            btnHAPUS.Name = "btnHAPUS";
            btnHAPUS.Size = new Size(75, 23);
            btnHAPUS.TabIndex = 15;
            btnHAPUS.Text = "HAPUS";
            btnHAPUS.UseVisualStyleBackColor = true;
            btnHAPUS.Click += btnHAPUS_Click_1;
            // 
            // FormDataBuku
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(698, 484);
            Controls.Add(btnHAPUS);
            Controls.Add(dgvBuku);
            Controls.Add(txtTahunTerbit);
            Controls.Add(txtPenerbit);
            Controls.Add(txtJudulBuku);
            Controls.Add(txtPengarang);
            Controls.Add(txtISBN);
            Controls.Add(btnTUTUP);
            Controls.Add(btnSIMPAN);
            Controls.Add(lblTahunTerbit);
            Controls.Add(lblPenerbit);
            Controls.Add(lblJudulBuku);
            Controls.Add(lblPengarang);
            Controls.Add(lblISBN);
            Controls.Add(lblBuku);
            Name = "FormDataBuku";
            Text = "FormDataBuku";
            Load += FormDataBuku_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBuku).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuku;
        private Label lblISBN;
        private Label lblPengarang;
        private Label lblJudulBuku;
        private Label lblPenerbit;
        private Label lblTahunTerbit;
        private Button btnSIMPAN;
        private Button btnTUTUP;
        private TextBox txtISBN;
        private TextBox txtPengarang;
        private TextBox txtJudulBuku;
        private TextBox txtPenerbit;
        private TextBox txtTahunTerbit;
        private DataGridView dgvBuku;
        private Button btnHAPUS;
    }
}