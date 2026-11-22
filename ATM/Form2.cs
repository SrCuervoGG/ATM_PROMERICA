using System;
using System.IO;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace ATM
{
    public partial class Form2 : Form
    {
        private string nombreUsuario = "";

        public Form2(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;

            lblBIENVENIDO.Text = "Bienvenido, " + nombreUsuario;

            CargarDatosUsuario();
        }

        public Form2() { InitializeComponent(); }

        private void CargarDatosUsuario()
        {
            try
            {
                using (SqlConnection conexion = new ConexionBD().AbrirConexion())
                {
                    string query = "SELECT Saldo, FotoPerfil FROM CuentasBancarias WHERE NumeroTarjeta = @Tarjeta";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Tarjeta", nombreUsuario);

                        using (SqlDataReader lector = cmd.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                // 1. Pongo el Saldo
                                if (lector["Saldo"] != DBNull.Value)
                                {
                                    decimal saldo = Convert.ToDecimal(lector["Saldo"]);
                                    lblSaldo.Text = "$" + saldo.ToString("N2");
                                    lblSaldo.Visible = true;
                                }

                                // 2. pongo las Fotos de Perfil
                                if (lector["FotoPerfil"] != DBNull.Value)
                                {
                                    byte[] bytesImagen = (byte[])lector["FotoPerfil"];
                                    using (MemoryStream ms = new MemoryStream(bytesImagen))
                                    {
                                        pictureBox1.Image = Image.FromStream(ms);
                                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ModificarSaldo(decimal montoCambio, string tipoTransaccion)
        {
            try
            {
                using (SqlConnection conexion = new ConexionBD().AbrirConexion())
                {
                    string query = "UPDATE CuentasBancarias SET Saldo = Saldo + @Monto WHERE NumeroTarjeta = @Tarjeta";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Monto", montoCambio);
                        cmd.Parameters.AddWithValue("@Tarjeta", nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarDatosUsuario();
                MessageBox.Show($"{tipoTransaccion} realizado con éxito.", "Transacción Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la transacción: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnEFECTIVO_Click(object sender, EventArgs e) => CambiarFormulario(new FormRetiro(nombreUsuario));
        private void btnDEPOSITO_Click(object sender, EventArgs e) => CambiarFormulario(new DEPOSITO(nombreUsuario));

        private void CambiarFormulario(Form nuevoFormulario)
        {
            nuevoFormulario.MdiParent = this.MdiParent;
            nuevoFormulario.Show();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void btnREGRESAR_Click(object sender, EventArgs e)
        {
            CambiarFormulario(new Form1());
        }
    }
}