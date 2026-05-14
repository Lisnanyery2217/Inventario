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
    public partial class FrmCategoria : Form
    {
        private CategoriaBLL bl = new CategoriaBLL();
        private int idSeleccionado = 0;

        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {
            dataGridcat.DataSource = bl.Listar();

            dataGridcat.ReadOnly = true;
            dataGridcat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridcat.MultiSelect = false;
            dataGridcat.AutoGenerateColumns = true;

            if (dataGridcat.Columns["Estado"] != null)
                dataGridcat.Columns["Estado"].Visible = false;

            if (dataGridcat.Columns["Id_Categoria"] != null)
                dataGridcat.Columns["Id_Categoria"].Visible = false;
        }

        private void dataGridcat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridcat.CurrentRow != null)
            {
                idSeleccionado = Convert.ToInt32(
                    dataGridcat.CurrentRow.Cells["Id_Categoria"].Value);

                textcat.Text =
                    dataGridcat.CurrentRow.Cells["Nombre"].Value.ToString();
            }
        }

        private void btnGdr_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textcat.Text))
                {
                    MessageBox.Show("Debe escribir el nombre de la categoría");
                    return;
                }

                Categorias c = new Categorias
                {
                    Id_Categoria = idSeleccionado,
                    Nombre = textcat.Text.Trim(),
                    Estado = true
                };

                bl.Guardar(c);

                MessageBox.Show("Categoría guardada correctamente");

                Limpiar();
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnElm_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una categoría para eliminar");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Seguro que desea eliminar esta categoría?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                bl.Eliminar(idSeleccionado);

                MessageBox.Show("Categoría eliminada correctamente");

                Limpiar();
                Listar();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            textcat.Clear();
            textcat.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
        
            Limpiar();
            dataGridcat.ClearSelection();
            textcat.Focus();
        }



    }
    
}
