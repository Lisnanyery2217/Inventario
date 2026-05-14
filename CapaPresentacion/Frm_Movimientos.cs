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
        public partial class Frm_Movimientos : Form
        {
            MovimientoBLL bll = new MovimientoBLL();
            ProductoBLL productoBLL = new ProductoBLL();
            ProveedorBLL proveedorBLL = new ProveedorBLL();
            ClientesBLL clienteBLL = new ClientesBLL();

            public Usuario usuario;

            public Frm_Movimientos()
            {
                InitializeComponent();
            }

            private void Frm_Movimientos_Load(object sender, EventArgs e)
            {
                if (usuario != null)
                {
                    txtUsuario.Text = usuario.Nombre;
                    txtUsuario.ReadOnly = true;
                }

                txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtFecha.ReadOnly = true;

                txtNumero.ReadOnly = true;
                txtNumero.Text = bll.ObtenerProximoMovimiento().ToString();

                this.Text = "Sistema de Inventario - Usuario: " + txtUsuario.Text;

                cmbTipoMovimiento.Items.Add("Entrada");
                cmbTipoMovimiento.Items.Add("Salida");

                CargarProductos();
                CargarProveedores();
                CargarClientes();

                dgvDetalle.Columns.Add("IdProducto", "IdProducto");
                dgvDetalle.Columns.Add("Producto", "Producto");
                dgvDetalle.Columns.Add("Categoria", "Categoria");
                dgvDetalle.Columns.Add("Cantidad", "Cantidad");

                dgvDetalle.Columns["IdProducto"].Visible = false;

                dgvDetalle.ReadOnly = true;
                dgvDetalle.AllowUserToAddRows = false;
            }

            private void CargarProductos()
            {
                cmbProducto.DataSource = productoBLL.MostrarProductos();
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "Id_Producto";
            }

            private void CargarProveedores()
            {
                cmbProveedor.DataSource = proveedorBLL.MostrarProveedores();
                cmbProveedor.DisplayMember = "Nombre";
                cmbProveedor.ValueMember = "Id_Proveedor";
            }

            private void CargarClientes()
            {
                cmbCliente.DataSource = clienteBLL.MostrarClientes();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "Id_cliente";
            }

            private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    MessageBox.Show("Solo números en la cantidad");
                    e.Handled = true;
                }
            }

            private void btnAgregar_Click(object sender, EventArgs e)
            {
                if (cmbProducto.Text == "" || txtCantidad.Text == "")
                {
                    MessageBox.Show("Seleccione producto y cantidad");
                    return;
                }

                DataRowView fila = (DataRowView)cmbProducto.SelectedItem;

                dgvDetalle.Rows.Add(
                    fila["Id_Producto"],
                    fila["Nombre"],
                    fila["Categoria"],
                    txtCantidad.Text
                );

                txtCantidad.Clear();
            }

            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (dgvDetalle.Rows.Count == 0)
                {
                    MessageBox.Show("No hay registros");
                    return;
                }

                if (dgvDetalle.CurrentRow != null)
                {
                    dgvDetalle.Rows.Remove(dgvDetalle.CurrentRow);
                }
            }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbTipoMovimiento.Text == "")
            {
                MessageBox.Show("Seleccione tipo de movimiento");
                return;
            }

            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar productos");
                return;
            }

            Movimiento m = new Movimiento();
            m.TipoMovimiento = cmbTipoMovimiento.Text;
            m.IdUsuario = usuario.Id_Usuario;

            // 🔥 VALIDACIÓN DE CLIENTE
            if (cmbTipoMovimiento.Text == "Salida")
            {
                if (cmbCliente.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un cliente");
                    return;
                }

                m.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            }
            else
            {
                m.IdCliente = null;
            }

            int idMovimiento = bll.GuardarMovimiento(m);

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;

                DetalleMovimiento d = new DetalleMovimiento();

                d.IdMovimiento = idMovimiento;
                d.IdProducto = Convert.ToInt32(row.Cells["IdProducto"].Value);
                d.Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);

                bll.GuardarDetalle(d);
            }

            MessageBox.Show("Movimiento guardado correctamente");

            // 🔥 👉 AQUÍ AGREGAS ESTO
            FrmReporte frm = new FrmReporte();
            frm.IdMovimiento = idMovimiento;
            frm.ShowDialog();

            Limpiar();

            txtNumero.Text = bll.ObtenerProximoMovimiento().ToString();
        }
        private void btnCancelar_Click(object sender, EventArgs e)
            {
                Limpiar();
            }

            private void btnSalir_Click(object sender, EventArgs e)
            {
                this.Close();
            }

            private void Limpiar()
            {
                cmbTipoMovimiento.SelectedIndex = -1;
                cmbProducto.SelectedIndex = -1;
                cmbProveedor.SelectedIndex = -1;
                cmbCliente.SelectedIndex = -1;

                txtCantidad.Clear();
                dgvDetalle.Rows.Clear();

                txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }

            private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                if (dgvDetalle.CurrentRow != null)
                {
                    txtCantidad.Text = dgvDetalle.CurrentRow.Cells["Cantidad"].Value.ToString();
                    cmbProducto.Text = dgvDetalle.CurrentRow.Cells["Producto"].Value.ToString();
                }
            }

        private void gbDetalle_Enter(object sender, EventArgs e)
        {

        }
    }
    }










