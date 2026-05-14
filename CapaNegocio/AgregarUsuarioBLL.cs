using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{


        public class GestionUsuarioBLL
        {
            GestionUsuarioDAL dal = new GestionUsuarioDAL();

            public void AgregarUsuario(UsuarioEntidad u)
            {
                if (string.IsNullOrWhiteSpace(u.Nombre) ||
                    string.IsNullOrWhiteSpace(u.Username) ||
                    string.IsNullOrWhiteSpace(u.Password))
                {
                    throw new Exception("Todos los campos son obligatorios");
                }

                dal.AgregarUsuario(u);
            }

            public DataTable ListarUsuarios()
            {
                return dal.ListarUsuarios();
            }

            public void ActualizarUsuario(UsuarioEntidad u)
            {
                dal.ActualizarUsuario(u);
            }

            public void EliminarUsuario(int id)
            {
                dal.EliminarUsuario(id);
            }
        }
    }



