namespace TugasPakHusaiAgniZayadi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDataBuku fs = new FormDataBuku();
            fs.ShowDialog();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
