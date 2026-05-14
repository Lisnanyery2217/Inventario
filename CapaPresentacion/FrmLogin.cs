using CapaNegocio;
using CapaEntidades;
using System;
using System.Data;
using System.Windows.Forms;


namespace CapaPresentacion
{


        public partial class FrmLogin : Form
        {
            UsuarioBLL bll = new UsuarioBLL();
            int intentos = 0;

            public FrmLogin()
            {
                InitializeComponent();
            }

            private void FrmLogin_Load(object sender, EventArgs e)
            {

            }

            private void btnIngresar_Click(object sender, EventArgs e)
            {
                if (txtUsuario.Text == "" || txtPassword.Text == "")
                {
                    MessageBox.Show("Debe ingresar usuario y contraseña");
                    return;
                }

                DataTable tabla = bll.Login(txtUsuario.Text, txtPassword.Text);

                if (tabla.Rows.Count > 0)
                {
                  
                    Usuario u = new Usuario();
                    u.Nombre = tabla.Rows[0]["Nombre"].ToString();
                    u.Id_Usuario = Convert.ToInt32(tabla.Rows[0]["Id_Usuario"]);
                    u.Id_Rol = Convert.ToInt32(tabla.Rows[0]["Id_Rol"]);


             
                if (u.Id_Rol == 1)
                    u.Rol = "Administrador";
                else if (u.Id_Rol == 2)
                    u.Rol = "Almacén";
                else if (u.Id_Rol == 3)
                    u.Rol = "Consulta";
                else
                    u.Rol = "Usuario";

                MessageBox.Show("Bienvenido " + u.Nombre);

                
                    FrmPrincipal frm = new FrmPrincipal(u);
                    frm.Show();

                    this.Hide();
                }
                else
                {
                    intentos++;

                    MessageBox.Show("Usuario o contraseña incorrectos");

                    if (intentos == 3)
                    {
                        MessageBox.Show("Intentos agotados");
                        Application.Exit();
                    }
                }
            }

          
            private void txtPassword_TextChanged(object sender, EventArgs e)
            {
                
            }
        }
    }


