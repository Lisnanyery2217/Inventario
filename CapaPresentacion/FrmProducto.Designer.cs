namespace CapaPresentacion
{
    partial class FrmProducto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtprc = new System.Windows.Forms.TextBox();
            this.txtnom = new System.Windows.Forms.TextBox();
            this.cmbpvd = new System.Windows.Forms.ComboBox();
            this.cmbCat = new System.Windows.Forms.ComboBox();
            this.txtsck = new System.Windows.Forms.TextBox();
            this.btnelim = new System.Windows.Forms.Button();
            this.btngdr = new System.Windows.Forms.Button();
            this.datagridpro = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.datagridpro)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(583, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Proveedor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(583, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Categoria";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(230, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Precio";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label4.Location = new System.Drawing.Point(230, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nombre";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(915, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Stock";
            // 
            // txtprc
            // 
            this.txtprc.Location = new System.Drawing.Point(316, 187);
            this.txtprc.Name = "txtprc";
            this.txtprc.Size = new System.Drawing.Size(157, 26);
            this.txtprc.TabIndex = 5;
            // 
            // txtnom
            // 
            this.txtnom.Location = new System.Drawing.Point(316, 120);
            this.txtnom.Name = "txtnom";
            this.txtnom.Size = new System.Drawing.Size(146, 26);
            this.txtnom.TabIndex = 6;
            // 
            // cmbpvd
            // 
            this.cmbpvd.FormattingEnabled = true;
            this.cmbpvd.Location = new System.Drawing.Point(689, 179);
            this.cmbpvd.Name = "cmbpvd";
            this.cmbpvd.Size = new System.Drawing.Size(121, 28);
            this.cmbpvd.TabIndex = 7;
            // 
            // cmbCat
            // 
            this.cmbCat.FormattingEnabled = true;
            this.cmbCat.Location = new System.Drawing.Point(689, 126);
            this.cmbCat.Name = "cmbCat";
            this.cmbCat.Size = new System.Drawing.Size(121, 28);
            this.cmbCat.TabIndex = 8;
            // 
            // txtsck
            // 
            this.txtsck.Location = new System.Drawing.Point(985, 123);
            this.txtsck.Name = "txtsck";
            this.txtsck.Size = new System.Drawing.Size(100, 26);
            this.txtsck.TabIndex = 9;
            // 
            // btnelim
            // 
            this.btnelim.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnelim.ForeColor = System.Drawing.Color.White;
            this.btnelim.Location = new System.Drawing.Point(1295, 295);
            this.btnelim.Name = "btnelim";
            this.btnelim.Size = new System.Drawing.Size(88, 42);
            this.btnelim.TabIndex = 10;
            this.btnelim.Text = "Eliminar";
            this.btnelim.UseVisualStyleBackColor = false;
            this.btnelim.Click += new System.EventHandler(this.btnelim_Click);
            // 
            // btngdr
            // 
            this.btngdr.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btngdr.ForeColor = System.Drawing.Color.White;
            this.btngdr.Location = new System.Drawing.Point(1181, 296);
            this.btngdr.Name = "btngdr";
            this.btngdr.Size = new System.Drawing.Size(88, 41);
            this.btngdr.TabIndex = 11;
            this.btngdr.Text = "Guardar";
            this.btngdr.UseVisualStyleBackColor = false;
            this.btngdr.Click += new System.EventHandler(this.btngdr_Click);
            // 
            // datagridpro
            // 
            this.datagridpro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagridpro.Location = new System.Drawing.Point(222, 247);
            this.datagridpro.Name = "datagridpro";
            this.datagridpro.ReadOnly = true;
            this.datagridpro.RowHeadersWidth = 62;
            this.datagridpro.RowTemplate.Height = 28;
            this.datagridpro.Size = new System.Drawing.Size(898, 370);
            this.datagridpro.TabIndex = 12;
            this.datagridpro.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagridpro_CellClick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label6.Location = new System.Drawing.Point(610, 24);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 46);
            this.label6.TabIndex = 13;
            this.label6.Text = "Producto";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLimpiar.Location = new System.Drawing.Point(1242, 354);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(88, 41);
            this.btnLimpiar.TabIndex = 14;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // FrmProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1419, 652);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.datagridpro);
            this.Controls.Add(this.btngdr);
            this.Controls.Add(this.btnelim);
            this.Controls.Add(this.txtsck);
            this.Controls.Add(this.cmbCat);
            this.Controls.Add(this.cmbpvd);
            this.Controls.Add(this.txtnom);
            this.Controls.Add(this.txtprc);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmProducto";
            this.Text = "FrmProducto";
            this.Load += new System.EventHandler(this.FrmProducto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.datagridpro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtprc;
        private System.Windows.Forms.TextBox txtnom;
        private System.Windows.Forms.ComboBox cmbpvd;
        private System.Windows.Forms.ComboBox cmbCat;
        private System.Windows.Forms.TextBox txtsck;
        private System.Windows.Forms.Button btnelim;
        private System.Windows.Forms.Button btngdr;
        private System.Windows.Forms.DataGridView datagridpro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLimpiar;
    }
}