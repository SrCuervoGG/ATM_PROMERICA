using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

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
            // 1. Validar que las cajas no estén vacías
            if (string.IsNullOrEmpty(txtUSUARIO.Text) || string.IsNullOrEmpty(txtPIN.Text))
            {
                MessageBox.Show("Por favor, ingrese un usuario y un PIN válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // 2. Probar credenciales contra la base de datos BancoDB
                ConexionBD conexionBD = new ConexionBD();

                try
                {
                    using (SqlConnection conexion = conexionBD.AbrirConexion())
                    {
                        string query = "SELECT COUNT(1) FROM CuentasBancarias WHERE NumeroTarjeta = @Tarjeta AND Contrasena = @Pass";

                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Tarjeta", txtUSUARIO.Text.Trim());
                            cmd.Parameters.AddWithValue("@Pass", txtPIN.Text.Trim());

                            int resultado = Convert.ToInt32(cmd.ExecuteScalar());

                            if (resultado > 0)
                            {
                                MessageBox.Show("¡Acceso exitoso!", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Se pasa el usuario a Form2 tal como tenías programado
                                Form2 form2 = new Form2(txtUSUARIO.Text);
                                form2.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Número de tarjeta o PIN incorrectos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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