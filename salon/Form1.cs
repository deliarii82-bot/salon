namespace salon
{
    public partial class Form1 : Form
    {
        private List<string> daftarbooking = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbjk.Items.Add("Laki-Laki");
            cbjk.Items.Add("Perempuan");

            dtgl.MinDate = DateTime.Today;
            dtgl.Value = DateTime.Today;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            txtNama.Focus();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (rdcash.Checked)
            {
                // Kalau pilih Cash
                txtUB.ReadOnly = false; // bisa isi nominal uang bayar
                txtUK.ReadOnly = true;  

                txtUB.Focus();
            }
        }

        private void cbPotongRambut_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaUtama();
        }

        private void cbjk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtHarga_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbHair_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaUtama();
        }

        private void cbCatRambut_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaUtama();
        }
        private void HitungHargaUtama()
        {
            int total = 0;
            if (cbPotongRambut.Checked) total += 80000;
            if (cbHair.Checked) total += 100000;
            if (cbCatRambut.Checked) total += 150000;

            txthargaut.Text = total.ToString();
        }
        private void cbstyling_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaTambahan();
        }

        private void cbcuci_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaTambahan();

        }

        private void cbvitamin_CheckedChanged(object sender, EventArgs e)
        {
            HitungHargaTambahan();

        }

        private void HitungHargaTambahan()
        {
            int total = 0;
            if (cbstyling.Checked) total += 40000;
            if (cbcuci.Checked) total += 30000;
            if (cbvitamin.Checked) total += 50000;

            txthargatam.Text = total.ToString();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            if (!cbPotongRambut.Checked && !cbHair.Checked && !cbCatRambut.Checked)
            {
                MessageBox.Show("Layanan utama harus dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hargaUtama = 0;
            int hargaTambahan = 0;
            int total = 0;

            int.TryParse(txthargaut.Text, out hargaUtama);
            int.TryParse(txthargatam.Text, out hargaTambahan);

            total = hargaUtama + hargaTambahan;
            txtTotal.Text = total.ToString();

            if (total > 120000)
            {
                MessageBox.Show("Anda mendapat diskon 20%!", "Diskon", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Mohon Maaf Anda Tidak Mendapat Diskon", "Diskon", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txthargatam_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUB_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUB.Text))
            {
                txtUK.Clear();
                return;
            }

            double totalBayar = 0;
            double uangBayar = 0;
            double.TryParse(txtTotal.Text, out totalBayar);
            double.TryParse(txtUB.Text, out uangBayar);

            double kembalian = uangBayar - totalBayar;

            if (kembalian < 0)
            {
                txtUK.Text = $"Kurang Rp {Math.Abs(kembalian):N0}";
            }
            else
            {
                txtUK.Text = $"Rp {kembalian:N0}";
            }
        }



        private void btnTambah_Click(object sender, EventArgs e)
        {
            List<string> LayananUtama = new List<string>();
            if (cbPotongRambut.Checked) LayananUtama.Add("Potong Rambut");
            if (cbHair.Checked) LayananUtama.Add("Hair Spa");
            if (cbCatRambut.Checked) LayananUtama.Add("Cat Rambut");

            List<string> LayananTambahan = new List<string>();
            if (cbstyling.Checked) LayananTambahan.Add("Styling Rambut");
            if (cbcuci.Checked) LayananTambahan.Add("Cuci Rambut");
            if (cbvitamin.Checked) LayananTambahan.Add("Vitamin Rambut");

            if (string.IsNullOrWhiteSpace(txtNama.Text) || LayananUtama.Count == 0)
            {
                MessageBox.Show("Silahkan isi data booking terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string metode = "";
            if (rdqris.Checked) metode = "QRIS";
            else if (rdcash.Checked) metode = "Cash";
            else
            {
                MessageBox.Show("Pilih metode pembayaran terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string data =
                $"{txtNama.Text} | {cbjk.Text} | {dtgl.Text} | " +
                $"{string.Join(",", LayananUtama)} | {txthargaut.Text} | " +
                $"{string.Join(",", LayananTambahan)} | {txthargatam.Text} | {txtTotal.Text} | {metode}";

            listbooking.Items.Add(data);
            daftarbooking.Add(data);

            MessageBox.Show("Data berhasil ditambahkan ke daftar booking.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (listbooking.SelectedIndex != -1)
            {
                daftarbooking.RemoveAt(listbooking.SelectedIndex);
                listbooking.Items.RemoveAt(listbooking.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Pilih list yang akan dihapus");
            }
        }

        private void btnbatal_Click(object sender, EventArgs e)
        {
            txtNama.Clear();
            txtNama.Clear();
            cbjk.SelectedIndex = -1;
            cbPotongRambut.Checked = false;
            cbHair.Checked = false;
            cbCatRambut.Checked = false;
            txthargaut.Clear();
            cbstyling.Checked = false;
            cbcuci.Checked = false;
            cbvitamin.Checked = false;
            txthargatam.Clear();
            txtTotal.Clear();
            txtUB.Clear();
            txtUK.Clear();
            rdcash.Checked = false;
            rdqris.Checked = false;
            txtdiskon.Clear();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Silakan isi data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // hapus semua simbol dan huruf, biar cuma angka yang tersisa
            string totalText = new string(txtTotal.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(totalText))
            {
                MessageBox.Show("Total Harga Belum Dihitung!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //int totalstlh = int.Parse(totalText);

            //double diskon = 0;
            //int totalSetelahDiskon = totalAwal;
            //if (totalAwal > 120000)
            //{
            //    diskon = totalAwal * 0.2;
            //    totalSetelahDiskon = (int)(totalAwal - diskon);
            //}


            string layananutama = "";
            if (cbPotongRambut.Checked) layananutama += "Potong Rambut, ";
            if (cbHair.Checked) layananutama += "Hair Spa, ";
            if (cbCatRambut.Checked) layananutama += "Cat Rambut, ";

            string layanantambahan = "";
            if (cbstyling.Checked) layanantambahan += "Styling Rambut, ";
            if (cbcuci.Checked) layanantambahan += "Cuci Rambut, ";
            if (cbvitamin.Checked) layanantambahan += "Vitamin Rambut, ";

            string struk = "";

            if (rdqris.Checked)
            {
                struk =
                "===========STRUK PEMBELIAN==========\n" +
                "Nama                       : " + txtNama.Text + "\n" +
                "Jenis Kelamin              : " + cbjk.Text + "\n" +
                "Tanggal                    : " + dtgl.Text + "\n" +
                "Layanan Utama              : " + layananutama.TrimEnd(',', ' ') + "\n" +
                "Harga Layanan              : " + txthargaut.Text + "\n" +
                "Layanan Tambahan           : " + layanantambahan.TrimEnd(',', ' ') + "\n" +
                "Harga Tambahan             : " + txthargatam.Text + "\n" +
                "Diskon                     : " + txtdiskon.Text + "\n" +
                "Total Harga                : " + txtTotal.Text + "\n" +
                //"Total Setelah Diskon       : " + txtTotal.Text + "\n" +
                "Metode Pembayaran          : QRIS\n" +
                "===========TERIMA KASIH============";
            }
            else if (rdcash.Checked)
            {
                struk =
                "===========STRUK PEMBELIAN==========\n" +
                "Nama                       : " + txtNama.Text + "\n" +
                "Jenis Kelamin              : " + cbjk.Text + "\n" +
                "Tanggal                    : " + dtgl.Text + "\n" +
                "Layanan Utama              : " + layananutama.TrimEnd(',', ' ') + "\n" +
                "Harga Layanan              : " + txthargaut.Text + "\n" +
                "Layanan Tambahan           : " + layanantambahan.TrimEnd(',', ' ') + "\n" +
                "Harga Tambahan             : " + txthargatam.Text + "\n" +
                "Diskon                     : " + txtdiskon.Text + "\n" +
                "Total Harga                : " + txtTotal.Text + "\n" +
                //"Total Setelah Diskon       : " + txtTotal.Text + "\n" +
                "Uang Bayar                 : " + txtUB.Text + "\n" +
                "Uang Kembali               : " + txtUK.Text + "\n" +
                "Metode Pembayaran          : Cash\n" +
                "===========TERIMA KASIH============";
            }
            else
            {
                MessageBox.Show("Silakan pilih metode pembayaran terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(struk, "Struk Pembayaran");

            txtNama.Clear();
            cbjk.SelectedIndex = -1;
            cbPotongRambut.Checked = false;
            cbHair.Checked = false;
            cbCatRambut.Checked = false;
            txthargaut.Clear();
            cbstyling.Checked = false;
            cbcuci.Checked = false;
            cbvitamin.Checked = false;
            txthargatam.Clear();
            txtTotal.Clear();
            txtUB.Clear();
            txtUK.Clear();
            rdcash.Checked = false;
            rdqris.Checked = false;
            txtdiskon.Clear();
        }

        private void txtUK_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listbooking.SelectedIndex >= 0)
            {
                string data = listbooking.SelectedItem.ToString();
                string[] bagian = data.Split('|');

                if (bagian.Length >= 9)
                {
                    txtNama.Text = bagian[0].Trim();
                    cbjk.Text = bagian[1].Trim();
                    dtgl.Text = bagian[2].Trim();

                    // Reset semua checkbox dulu
                    cbPotongRambut.Checked = false;
                    cbHair.Checked = false;
                    cbCatRambut.Checked = false;
                    cbcuci.Checked = false;
                    cbvitamin.Checked = false;
                    cbstyling.Checked = false;

                    // Layanan utama
                    string layananutama = bagian[3].Trim();
                    if (layananutama.Contains("Potong")) cbPotongRambut.Checked = true;
                    if (layananutama.Contains("Hair Spa")) cbHair.Checked = true;
                    if (layananutama.Contains("Cat Rambut")) cbCatRambut.Checked = true;

                    // Harga utama
                    txthargaut.Text = bagian[4].Trim();

                    // Layanan tambahan
                    string layanantambahan = bagian[5].Trim();
                    if (layanantambahan.Contains("Cuci")) cbcuci.Checked = true;
                    if (layanantambahan.Contains("Vitamin")) cbvitamin.Checked = true;
                    if (layanantambahan.Contains("Styling")) cbstyling.Checked = true;

                    // Harga tambahan & total
                    txthargatam.Text = bagian[6].Trim();
                    txtTotal.Text = bagian[7].Trim();

                    // Metode pembayaran
                    string metode = bagian[8].Trim();
                    rdqris.Checked = metode.Equals("QRIS", StringComparison.OrdinalIgnoreCase);
                    rdcash.Checked = metode.Equals("Cash", StringComparison.OrdinalIgnoreCase);
                }

                daftarbooking.RemoveAt(listbooking.SelectedIndex);
                listbooking.Items.RemoveAt(listbooking.SelectedIndex);

            }
            else
            {
                MessageBox.Show("Pilih List Terlebih Dahulu", "Pemberitahua", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btncari_Click(object sender, EventArgs e)
        {
            string keyword = txtcari.Text.ToLower();
            bool ketemu = false;

            // pastikan listbooking muncul dulu di awal
            listbooking.Visible = true;

            for (int i = 0; i < listbooking.Items.Count; i++)
            {
                string item = listbooking.Items[i].ToString().ToLower();

                if (item.Contains(keyword))
                {
                    listbooking.SelectedIndex = i;
                    ketemu = true;
                    break;
                }
            }

            if (!ketemu)
            {
                listbooking.Visible = false; // sembunyikan list
                MessageBox.Show("Data tidak ditemukan!");
            }
        }


        private void listbooking_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rdqris_CheckedChanged(object sender, EventArgs e)
        {
            txtUB.ReadOnly = true;
            txtUK.ReadOnly = true;

         
            txtUB.Clear();
            txtUK.Clear();

            
            btnTambah.Focus();

            MessageBox.Show ("SILAHKAN SCAN DISINI");

            
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndiskon_Click(object sender, EventArgs e)
        {
            double total = 0;
            double diskon = 0;
            double totalSetelahDiskon = 0;

            // Ambil total dari textbox total
            double.TryParse(txtTotal.Text, out total);

            // Kalau total > 120.000, dapat diskon 20%
            if (total > 120000)
            {
                diskon = total * 0.2; // 20%
                totalSetelahDiskon = total - diskon;

                MessageBox.Show(
                    $"Anda mendapat diskon 20%\nTotal diskon: Rp {diskon:N0}\nTotal setelah diskon: Rp {totalSetelahDiskon:N0}",
                    "Diskon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                diskon = 0;
                totalSetelahDiskon = total;

                MessageBox.Show(
                    "Mohon maaf, Anda tidak mendapat diskon, Silahkan Pilih Metode Pembayaran",
                    "Diskon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                rdcash.Focus();
                rdqris.Focus();
            }

            // Tampilkan jumlah diskon (bukan total akhir)
            txtdiskon.Text = diskon.ToString("N0");

            // Ubah total akhir di textbox total
            txtTotal.Text = totalSetelahDiskon.ToString("N0");

        }
    }
}
