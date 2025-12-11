using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Proyecto_Final.Clases;
using Proyecto_Final.Entidades;
using System.Data;

namespace Proyecto_Final.Datos
{
    public class UsuarioDatos
    {
        private readonly ConexionBD conexionBD = new ConexionBD();

        public Usuario ValidarLogin(string correo, string contraseña)
        {
            Usuario usuario = null;

            using (SqlConnection conn = conexionBD.AbrirConexion())
            {
                string query = "SELECT * FROM Usuarios WHERE Correo = @Correo AND Contraseña = @Contraseña";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Contraseña", contraseña);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario()
                            {
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                Nombre = reader["Nombre"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Contraseña = reader["Contraseña"].ToString(),
                                Rol = reader["Rol"].ToString()
                            };
                        }
                    }
                }

                conexionBD.CerrarConexion();
            }

            return usuario;
        }
    }
}
