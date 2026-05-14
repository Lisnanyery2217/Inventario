using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;

namespace CapaPresentacion
{

   
        public partial class FrmClientes : Form
        {
            ClientesBLL objBLL = new ClientesBLL();
            public Usuario usuario;

            public FrmClientes()
            {
                InitializeComponent();
            }

            
            private void FrmClientes_Load(object sender, EventArgs e)
            {
                MostrarClientes();
            }

            
            private void MostrarClientes()
            {
                dgvClientes.DataSource = objBLL.MostrarClientes();

              
                if (dgvClientes.Columns.Contains("Id_cliente"))
                {
                    dgvClientes.Columns["Id_cliente"].Visible = false;
                }

                if (dgvClientes.Columns.Contains("Estado_cliente"))
                {
                    dgvClientes.Columns["Estado_cliente"].Visible = false;
                }
            }

          
            private void Limpiar()
            {
                txtId.Text = "";
                txtNombre.Text = "";
                txtDireccion.Text = "";
                txtTelefono.Text = "";
                txtCorreo.Text = "";
            }

        
            private void btnGuardar_Click(object sender, EventArgs e)
            {
                try
                {
                    Clientes cli = new Clientes();

                    cli.Nombre = txtNombre.Text;
                    cli.Direccion = txtDireccion.Text;
                    cli.Telefono = txtTelefono.Text;
                    cli.Correo = txtCorreo.Text;

                    objBLL.InsertarCliente(cli);

                    MessageBox.Show("Cliente guardado correctamente");
                    MostrarClientes();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            private void btnEditar_Click(object sender, EventArgs e)
            {
                try
                {
                    Clientes cli = new Clientes();

                    cli.Id_cliente = Convert.ToInt32(txtId.Text);
                    cli.Nombre = txtNombre.Text;
                    cli.Direccion = txtDireccion.Text;
                    cli.Telefono = txtTelefono.Text;
                    cli.Correo = txtCorreo.Text;

                    objBLL.ActualizarCliente(cli);

                    MessageBox.Show("Cliente actualizado correctamente");
                    MostrarClientes();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            
            private void btnEliminar_Click(object sender, EventArgs e)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);

                    objBLL.EliminarCliente(id);

                    MessageBox.Show("Cliente eliminado correctamente");
                    MostrarClientes();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            private void btnMostrar_Click(object sender, EventArgs e)
            {
                MostrarClientes();
            }

            
            private void btnNuevo_Click(object sender, EventArgs e)
            {
                Limpiar();
            }

            private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                    txtId.Text = fila.Cells["Id_cliente"].Value.ToString();
                    txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                    txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
                    txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                    txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
                }
            }

            private void txtId_TextChanged(object sender, EventArgs e)
            {

            }
        }
    }




