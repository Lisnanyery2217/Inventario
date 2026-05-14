namespace CapaPresentacion
{
    partial class FrmCategoria
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textcat = new System.Windows.Forms.TextBox();
            this.label1cat = new System.Windows.Forms.Label();
            this.dataGridcat = new System.Windows.Forms.DataGridView();
            this.btnGdr = new System.Windows.Forms.Button();
            this.btnElm = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridcat)).BeginInit();
            this.SuspendLayout();
            // 
            // textcat
            // 
            this.textcat.Location = new System.Drawing.Point(368, 169);
            this.textcat.Name = "textcat";
            this.textcat.Size = new System.Drawing.Size(172, 26);
            this.textcat.TabIndex = 0;
            // 
            // label1cat
            // 
            this.label1cat.AutoSize = true;
            this.label1cat.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1cat.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1cat.Location = new System.Drawing.Point(313, 89);
            this.label1cat.Name = "label1cat";
            this.label1cat.Size = new System.Drawing.Size(313, 46);
            this.label1cat.TabIndex = 1;
            this.label1cat.Text = "Nombre Categoria";
            // 
            // dataGridcat
            // 
            this.dataGridcat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridcat.Location = new System.Drawing.Point(321, 228);
            this.dataGridcat.Name = "dataGridcat";
            this.dataGridcat.RowHeadersWidth = 62;
            this.dataGridcat.RowTemplate.Height = 28;
            this.dataGridcat.Size = new System.Drawing.Size(264, 315);
            this.dataGridcat.TabIndex = 2;
            this.dataGridcat.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridcat_CellClick);
            // 
            // btnGdr
            // 
            this.btnGdr.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnGdr.ForeColor = System.Drawing.Color.White;
            this.btnGdr.Location = new System.Drawing.Point(649, 270);
            this.btnGdr.Name = "btnGdr";
            this.btnGdr.Size = new System.Drawing.Size(100, 32);
            this.btnGdr.TabIndex = 3;
            this.btnGdr.Text = "Guardar";
            this.btnGdr.UseVisualStyleBackColor = false;
            this.btnGdr.Click += new System.EventHandler(this.btnGdr_Click);
            // 
            // btnElm
            // 
            this.btnElm.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnElm.ForeColor = System.Drawing.Color.White;
            this.btnElm.Location = new System.Drawing.Point(649, 337);
            this.btnElm.Name = "btnElm";
            this.btnElm.Size = new System.Drawing.Size(100, 31);
            this.btnElm.TabIndex = 5;
            this.btnElm.Text = "Eliminar";
            this.btnElm.UseVisualStyleBackColor = false;
            this.btnElm.Click += new System.EventHandler(this.btnElm_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLimpiar.Location = new System.Drawing.Point(656, 403);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(93, 32);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // FrmCategoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(958, 686);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnElm);
            this.Controls.Add(this.btnGdr);
            this.Controls.Add(this.dataGridcat);
            this.Controls.Add(this.label1cat);
            this.Controls.Add(this.textcat);
            this.Name = "FrmCategoria";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FrmCategoria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridcat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textcat;
        private System.Windows.Forms.Label label1cat;
        private System.Windows.Forms.DataGridView dataGridcat;
        private System.Windows.Forms.Button btnGdr;
        private System.Windows.Forms.Button btnElm;
        private System.Windows.Forms.Button btnLimpiar;
    }
}

