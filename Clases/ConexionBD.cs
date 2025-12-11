using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace Proyecto_Final.Clases
{
    public class ConexionBD
    {
        private readonly string cadenaConexion = "Server=LUIS\\SQLEXPRESS;Database=Proyecto_Final;Integrated Security=true;";
        protected SqlConnection conexion;

        public SqlConnection AbrirConexion()
        {
            if (conexion == null)
                conexion = new SqlConnection(cadenaConexion);

            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}
