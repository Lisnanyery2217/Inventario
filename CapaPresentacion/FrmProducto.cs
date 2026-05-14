using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{

        public partial class FrmProducto : Form
        {
            ProductoBLL productoBLL = new ProductoBLL();
            CategoriaBLL categoriaBLL = new CategoriaBLL();

            int idProductoSeleccionado = 0;

           
            public Usuario usuario;

            public FrmProducto()
            {
                InitializeComponent();
            }

            private void FrmProducto_Load(object sender, EventArgs e)
            {
                CargarProductos();
                CargarCategorias();
                CargarProveedores();
            }

            private void CargarProductos()
            {
                datagridpro.DataSource = productoBLL.MostrarProductos();

                if (datagridpro.Columns.Contains("Id_Producto"))
                    datagridpro.Columns["Id_Producto"].Visible = false;

                if (datagridpro.Columns.Contains("Id_Categoria"))
                    datagridpro.Columns["Id_Categoria"].Visible = false;

                if (datagridpro.Columns.Contains("Id_Proveedor"))
                    datagridpro.Columns["Id_Proveedor"].Visible = false;
            }

     
            private void CargarCategorias()
            {
                cmbCat.DataSource = categoriaBLL.Listar();
                cmbCat.DisplayMember = "Nombre";
                cmbCat.ValueMember = "Id_Categoria";
                cmbCat.SelectedIndex = -1;
            }

            private void CargarProveedores()
            {
                cmbpvd.DataSource = productoBLL.ListarProveedores();
                cmbpvd.DisplayMember = "Nombre";
                cmbpvd.ValueMember = "Id_Proveedor";
                cmbpvd.SelectedIndex = -1;
            }

           
            private bool Validar()
            {
                if (string.IsNullOrWhiteSpace(txtnom.Text))
                {
                    MessageBox.Show("Ingrese el nombre");
                    return false;
                }

                if (!decimal.TryParse(txtprc.Text, out _))
                {
                    MessageBox.Show("Precio inválido");
                    return false;
                }

                if (!int.TryParse(txtsck.Text, out _))
                {
                    MessageBox.Show("Stock inválido");
                    return false;
                }

                if (cmbCat.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione una categoría");
                    return false;
                }

                if (cmbpvd.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un proveedor");
                    return false;
                }

                return true;
            }

            private void btngdr_Click(object sender, EventArgs e)
            {
                if (!Validar()) return;

                try
                {
                    Producto p = new Producto
                    {
                        Nombre = txtnom.Text,
                        Precio = Convert.ToDecimal(txtprc.Text),
                        Stock = Convert.ToInt32(txtsck.Text),
                        Id_Categoria = Convert.ToInt32(cmbCat.SelectedValue),
                        Id_Proveedor = Convert.ToInt32(cmbpvd.SelectedValue)
                    };

                    if (idProductoSeleccionado == 0)
                    {
                        productoBLL.InsertarProducto(p);
                        MessageBox.Show("Producto guardado");
                    }
                    else
                    {
                        p.Id_Producto = idProductoSeleccionado;
                        productoBLL.ActualizarProducto(p);
                        MessageBox.Show("Producto actualizado");
                    }

                    Limpiar();
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            private void btnelim_Click(object sender, EventArgs e)
            {
                if (idProductoSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }

                DialogResult r = MessageBox.Show(
                    "¿Seguro que deseas eliminar este producto?",
                    "Confirmar",
                    MessageBoxButtons.YesNo);

                if (r == DialogResult.No) return;

                productoBLL.EliminarProducto(idProductoSeleccionado);

                MessageBox.Show("Producto eliminado");

                Limpiar();
                CargarProductos();
            }

            private void datagridpro_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow fila = datagridpro.Rows[e.RowIndex];

                    idProductoSeleccionado = Convert.ToInt32(fila.Cells["Id_Producto"].Value);

                    txtnom.Text = fila.Cells["Nombre"].Value.ToString();
                    txtprc.Text = fila.Cells["Precio"].Value.ToString();
                    txtsck.Text = fila.Cells["Stock"].Value.ToString();

                    cmbCat.SelectedValue = fila.Cells["Id_Categoria"].Value;
                    cmbpvd.SelectedValue = fila.Cells["Id_Proveedor"].Value;
                }
            }

         
            private void Limpiar()
            {
                txtnom.Clear();
                txtprc.Clear();
                txtsck.Clear();

                cmbCat.SelectedIndex = -1;
                cmbpvd.SelectedIndex = -1;

                idProductoSeleccionado = 0;
            }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
        
            Limpiar();

           
            datagridpro.ClearSelection();

         
            txtnom.Focus();
        }


    }
    

  }
