using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{

   
        public class MovimientoDAL
        {
            // 🔥 INSERTAR MOVIMIENTO (CORREGIDO)
            public int InsertarMovimiento(Movimiento m)
            {
                int idMovimiento = 0;

                using (SqlConnection cn = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("Sp_Insertar_Movimiento", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Tipo_Movimiento", m.TipoMovimiento);
                    cmd.Parameters.AddWithValue("@Id_Usuario", m.IdUsuario);

                    // 🔥 CORRECCIÓN CLAVE: ENVIAR CLIENTE
                    cmd.Parameters.AddWithValue("@Id_Cliente", (object)m.IdCliente ?? DBNull.Value);

                    cn.Open();

                    idMovimiento = Convert.ToInt32(cmd.ExecuteScalar());

                    cn.Close();
                }

                return idMovimiento;
            }

            // 🔥 INSERTAR DETALLE (CORRECTO)
            public void InsertarDetalle(DetalleMovimiento d)
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("Sp_Insertar_Detalle_Movimiento", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Movimiento", d.IdMovimiento);
                    cmd.Parameters.AddWithValue("@Id_Producto", d.IdProducto);
                    cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }

            // 🔵 OBTENER NUMERO AUTOMATICO
            public int ObtenerProximoMovimiento()
            {
                int numero = 0;

                using (SqlConnection cn = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Id_Movimiento),0)+1 FROM Movimientos", cn);

                    cn.Open();
                    numero = Convert.ToInt32(cmd.ExecuteScalar());
                    cn.Close();
                }

                return numero;
            }
        }
    }






