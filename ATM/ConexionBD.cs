using Microsoft.Data.SqlClient;

namespace ATM
{
    public class ConexionBD
    {
        // Conecto la base de datos BancoDB con confianza de certificado para evitar el error
        private string cadenaConexion = @"Server=.\SQLEXPRESS; Database=BancoDB; Integrated Security=true; TrustServerCertificate=True;";

        public SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}