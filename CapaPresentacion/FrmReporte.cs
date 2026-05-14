using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;


namespace CapaPresentacion
{

        public partial class FrmReporte : Form
        {
            
            public int? IdMovimiento = null;

            
            public FrmReporte()
            {
                InitializeComponent();
            }

            
            public FrmReporte(int idMovimiento) : this()
            {
                IdMovimiento = idMovimiento;
            }

            private void FrmReporte_Load(object sender, EventArgs e)
            {
                try
                {
                    SqlConnection con = new SqlConnection("Data Source=DESKTOP-AN7T80I\\LISNANYERY;Initial Catalog=Inventario;Integrated Security=True");

                    SqlDataAdapter da = new SqlDataAdapter("Sp_Reporte_Movimientos", con);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;

                
                    da.SelectCommand.Parameters.AddWithValue("@Id_Movimiento",
                        (object)IdMovimiento ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

              
                    reportViewer1.LocalReport.ReportPath = "Report1.rdlc";

                    reportViewer1.LocalReport.DataSources.Clear();

                 
                    ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                    reportViewer1.LocalReport.DataSources.Add(rds);

                    reportViewer1.RefreshReport();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }





