using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class ProductoBLL
    {
        ProductoDAL dal = new ProductoDAL();

        public DataTable MostrarProductos()
        {
            return dal.MostrarProductos();
        }

        public void InsertarProducto(Producto obj)
        {
            dal.InsertarProducto(obj);
        }

        public void ActualizarProducto(Producto obj)
        {
            dal.ActualizarProducto(obj);
        }

        public void EliminarProducto(int id)
        {
            dal.EliminarProducto(id);
        }

        public DataTable ListarProveedores()
        {
            return dal.ListarProveedores();
        }
    }
}