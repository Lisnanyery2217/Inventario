using CapaEntidades;
using CapaPresentacion;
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



namespace CapaPresentacion
{
        public partial class FrmPrincipal : Form
        {
            public Usuario usuario;

            public FrmPrincipal()
            {
                InitializeComponent();
            }

            public FrmPrincipal(Usuario u)
            {
                InitializeComponent();
                usuario = u;
            }

            private void FrmPrincipal_Load(object sender, EventArgs e)
            {
                if (usuario == null)
                {
                    MessageBox.Show("No se ha iniciado sesión correctamente");
                    return;
                }

                lblUsuario.Text = usuario.Nombre;
                lblRol.Text = usuario.Rol;



            if (usuario.Id_Rol == 2)
                {
                   
                    btnMvn.Enabled = true;
                    btnCategoria.Enabled = true;
                    btnProducto.Enabled = true;

                   
                    btnCliente.Enabled = false;
                    btnRgm.Enabled = false; 
                    button1.Enabled = false; 
                }

               
                if (usuario.Id_Rol == 3)
                {
                  
                    btnRgm.Enabled = true; 

                  
                    btnMvn.Enabled = false;
                    btnCategoria.Enabled = false;
                    btnProducto.Enabled = false;
                    btnCliente.Enabled = false;
                    button1.Enabled = false;
                }
            }

            
            private void btnMovimientos_Click(object sender, EventArgs e)
            {
                if (usuario.Id_Rol == 3)
                {
                    MessageBox.Show("No tienes permiso para acceder a esta opción");
                    return;
                }

            Frm_Movimientos frm = new Frm_Movimientos();
            frm.usuario = usuario; // 👈 AQUÍ LE PASAS EL USUARIO
            AbrirFormulario(frm);

           
        }

            
            private void btnCategoria_Click(object sender, EventArgs e)
            {
                if (usuario.Id_Rol == 3)
                {
                    MessageBox.Show("No tienes permiso para acceder a esta opción");
                    return;
                }

            AbrirFormulario(new FrmCategoria());
        }

           
            private void btnProducto_Click(object sender, EventArgs e)
            {
                if (usuario.Id_Rol == 3)
                {
                    MessageBox.Show("No tienes permiso para acceder a esta opción");
                    return;
                }

            AbrirFormulario(new FrmProducto());
        }

         
            private void btnCliente_Click(object sender, EventArgs e)
            {
                if (usuario.Id_Rol == 2 || usuario.Id_Rol == 3)
                {
                    MessageBox.Show("No tienes permiso para acceder a esta opción");
                    return;
                }

            AbrirFormulario(new FrmClientes());
        }

        
            private void btnRgm_Click(object sender, EventArgs e)
            {
            AbrirFormulario(new FrmConsultarMvm());
        }

          
            private void button1_Click(object sender, EventArgs e)
            {
                if (usuario.Id_Rol != 1)
                {
                    MessageBox.Show("No tienes permiso para acceder a esta opción");
                    return;
                }

            AbrirFormulario(new FrmAgregarUsuario());
        }

        
            private void btnLgn_Click(object sender, EventArgs e)
            {
                DialogResult r = MessageBox.Show(
                    "¿Seguro que deseas cerrar sesión?",
                    "Cerrar sesión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)

                {
                FrmLogin login = new FrmLogin();
                login.Show();
                this.Close();
            }
            }

            private void label1_Click(object sender, EventArgs e)
            {
                
            }

        private void lblRol_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }




        private void AbrirFormulario(Form formulario)
        {
            panelContenedor.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(formulario);
            formulario.Show();
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MenuVertical_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }







    
















