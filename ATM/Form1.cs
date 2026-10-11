namespace ATM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnINGRESAR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUSUARIO.Text) || string.IsNullOrEmpty(txtPIN.Text))
            {
                MessageBox.Show("Por favor, ingrese un usuario y un PIN válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                Form2 form2 = new Form2(txtUSUARIO.Text);
                form2.Show();
                this.Hide();
            }
        }

        private void btnLIMPIAR_Click(object sender, EventArgs e)
        {
            txtUSUARIO.Clear();
            txtPIN.Clear();
        }

        private void txtPIN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Evita que se ingrese un carácter no numérico
            }
        }
      
    }
}
