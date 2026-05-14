using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;


namespace CapaPresentacion
{

        public partial class FrmAgregarUsuario : Form
        {
            GestionUsuarioBLL bll = new GestionUsuarioBLL();

            public FrmAgregarUsuario()
            {
                InitializeComponent();
            }

            private void FrmAgregarUsuario_Load(object sender, EventArgs e)
            {
                CargarUsuarios();
                CargarRoles();

                
                txtFC.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtFC.ReadOnly = true;

                dataGridView1.CellClick += dataGridView1_CellClick;
            }

            private void CargarUsuarios()
            {
                dataGridView1.DataSource = bll.ListarUsuarios();

                if (dataGridView1.Columns.Contains("Id_Usuario"))
                    dataGridView1.Columns["Id_Usuario"].Visible = false;

                if (dataGridView1.Columns.Contains("Estado"))
                    dataGridView1.Columns["Estado"].Visible = false;

                if (dataGridView1.Columns.Contains("Password"))
                    dataGridView1.Columns["Password"].Visible = false;

                if (dataGridView1.Columns.Contains("Id_Rol"))
                    dataGridView1.Columns["Id_Rol"].Visible = false;
            }

            private void CargarRoles()
            {
                DataTable roles = new DataTable();

                roles.Columns.Add("Id_Rol");
                roles.Columns.Add("Nombre_Rol");

                roles.Rows.Add(1, "Administrador");
                roles.Rows.Add(2, "Almacen");
                roles.Rows.Add(3, "Consulta");

                cboRol.DataSource = roles;
                cboRol.DisplayMember = "Nombre_Rol";
                cboRol.ValueMember = "Id_Rol";
            }

            private void btnGuardar_Click(object sender, EventArgs e)
            {
                try
                {
                    UsuarioEntidad u = new UsuarioEntidad
                    {
                        Nombre = txtNmb.Text,
                        Username = txtUser.Text,
                        Password = txtNR.Text,
                        Id_Rol = Convert.ToInt32(cboRol.SelectedValue)
                    };

                    bll.AgregarUsuario(u);

                    MessageBox.Show("Usuario guardado correctamente");

                    Limpiar();
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            private void btnActualizar_Click(object sender, EventArgs e)
            {
                try
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        UsuarioEntidad u = new UsuarioEntidad
                        {
                            Id_Usuario = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id_Usuario"].Value),
                            Nombre = txtNmb.Text,
                            Username = txtUser.Text,
                            Password = txtNR.Text,
                            Id_Rol = Convert.ToInt32(cboRol.SelectedValue),
                            Estado = true
                        };

                        bll.ActualizarUsuario(u);

                        MessageBox.Show("Usuario actualizado");

                        Limpiar();
                        CargarUsuarios();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            private void btnEliminar_Click(object sender, EventArgs e)
            {
                try
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id_Usuario"].Value);

                        bll.EliminarUsuario(id);

                        MessageBox.Show("Usuario eliminado");

                        Limpiar();
                        CargarUsuarios();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (dataGridView1.CurrentRow != null)
                {
                    txtNmb.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Nombre"].Value);
                    txtUser.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Username"].Value);
                    txtNR.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["Password"].Value);

                    
                    if (dataGridView1.CurrentRow.Cells["Fecha_Creación"].Value != DBNull.Value)
                    {
                        txtFC.Text = Convert.ToDateTime(
                            dataGridView1.CurrentRow.Cells["Fecha_Creación"].Value
                        ).ToString("dd/MM/yyyy");
                    }

                    cboRol.SelectedValue = dataGridView1.CurrentRow.Cells["Id_Rol"].Value;
                }
            }

            private void Limpiar()
            {
                txtNmb.Clear();
                txtUser.Clear();
                txtNR.Clear();

                
                txtFC.Text = DateTime.Now.ToString("dd/MM/yyyy");

                cboRol.SelectedIndex = 0;
            }

            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                Limpiar();
                dataGridView1.ClearSelection();
                txtNmb.Focus();
            }
        }
    }




   






