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

        public partial class FrmConsultarMvm : Form
        {
            ConsultarMvmBLL bll = new ConsultarMvmBLL();

            public FrmConsultarMvm()
            {
                InitializeComponent();
            }

            private void FrmConsultarMvm_Load(object sender, EventArgs e)
            {
                CargarDatos();

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
            }


        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int idMovimiento = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                FrmReporte frm = new FrmReporte();
                frm.IdMovimiento = idMovimiento;

               
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un registro.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarDatos()
        {
          
            DataTable dt = bll.MostrarMovimientos();

            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;

            dataGridView1.Columns["Id_Movimiento"].Visible = false;
        }
    }
        
 }


