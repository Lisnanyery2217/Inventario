using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;


namespace CapaDatos
{


        public class GestionUsuarioDAL
        {
            // 🔥 CONEXIÓN REAL (CAMBIA SI TU BD TIENE OTRO NOMBRE)
            private readonly string conexion =
                "Server=DESKTOP-AN7T80I\\LISNANYERY;Database=Inventario;Trusted_Connection=True;";

            public void AgregarUsuario(UsuarioEntidad u)
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    SqlCommand cmd = new SqlCommand("SP_InsertarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                    cmd.Parameters.AddWithValue("@Username", u.Username);
                    cmd.Parameters.AddWithValue("@Password", u.Password);
                    cmd.Parameters.AddWithValue("@Id_Rol", u.Id_Rol);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public DataTable ListarUsuarios()
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarUsuarios", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                return dt;
            }

            public void ActualizarUsuario(UsuarioEntidad u)
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Usuario", u.Id_Usuario);
                    cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                    cmd.Parameters.AddWithValue("@Username", u.Username);
                    cmd.Parameters.AddWithValue("@Password", u.Password);
                    cmd.Parameters.AddWithValue("@Id_Rol", u.Id_Rol);
                    cmd.Parameters.AddWithValue("@Estado", u.Estado);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public void EliminarUsuario(int id)
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    SqlCommand cmd = new SqlCommand("SP_EliminarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Usuario", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }




