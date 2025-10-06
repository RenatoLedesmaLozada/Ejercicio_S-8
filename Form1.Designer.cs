namespace Ejercicio3_S8
{
    partial class Form1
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
            this.lblCola1 = new System.Windows.Forms.Label();
            this.lblCola2 = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnPasar = new System.Windows.Forms.Button();
            this.txtDato = new System.Windows.Forms.TextBox();
            this.dgvCola1 = new System.Windows.Forms.DataGridView();
            this.Datos1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCola2 = new System.Windows.Forms.DataGridView();
            this.Datos2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCola1
            // 
            this.lblCola1.AutoSize = true;
            this.lblCola1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCola1.Location = new System.Drawing.Point(23, 24);
            this.lblCola1.Name = "lblCola1";
            this.lblCola1.Size = new System.Drawing.Size(108, 37);
            this.lblCola1.TabIndex = 2;
            this.lblCola1.Text = "Cola 1";
            // 
            // lblCola2
            // 
            this.lblCola2.AutoSize = true;
            this.lblCola2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCola2.Location = new System.Drawing.Point(261, 24);
            this.lblCola2.Name = "lblCola2";
            this.lblCola2.Size = new System.Drawing.Size(110, 37);
            this.lblCola2.TabIndex = 3;
            this.lblCola2.Text = "Cola 2";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.Location = new System.Drawing.Point(579, 242);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(151, 49);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnPasar
            // 
            this.btnPasar.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPasar.Location = new System.Drawing.Point(551, 371);
            this.btnPasar.Name = "btnPasar";
            this.btnPasar.Size = new System.Drawing.Size(202, 44);
            this.btnPasar.TabIndex = 6;
            this.btnPasar.Text = "Pasar datos";
            this.btnPasar.UseVisualStyleBackColor = true;
            this.btnPasar.Click += new System.EventHandler(this.btnPasar_Click);
            // 
            // txtDato
            // 
            this.txtDato.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDato.Location = new System.Drawing.Point(529, 192);
            this.txtDato.Name = "txtDato";
            this.txtDato.Size = new System.Drawing.Size(252, 44);
            this.txtDato.TabIndex = 7;
            // 
            // dgvCola1
            // 
            this.dgvCola1.AllowUserToDeleteRows = false;
            this.dgvCola1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCola1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Datos1});
            this.dgvCola1.Location = new System.Drawing.Point(30, 86);
            this.dgvCola1.Name = "dgvCola1";
            this.dgvCola1.ReadOnly = true;
            this.dgvCola1.Size = new System.Drawing.Size(208, 445);
            this.dgvCola1.TabIndex = 8;
            // 
            // Datos1
            // 
            this.Datos1.HeaderText = "Datos1";
            this.Datos1.Name = "Datos1";
            // 
            // dgvCola2
            // 
            this.dgvCola2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCola2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Datos2});
            this.dgvCola2.Location = new System.Drawing.Point(268, 86);
            this.dgvCola2.Name = "dgvCola2";
            this.dgvCola2.ReadOnly = true;
            this.dgvCola2.Size = new System.Drawing.Size(208, 445);
            this.dgvCola2.TabIndex = 9;
            // 
            // Datos2
            // 
            this.Datos2.HeaderText = "Datos2";
            this.Datos2.Name = "Datos2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(853, 618);
            this.Controls.Add(this.dgvCola2);
            this.Controls.Add(this.dgvCola1);
            this.Controls.Add(this.txtDato);
            this.Controls.Add(this.btnPasar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.lblCola2);
            this.Controls.Add(this.lblCola1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCola1;
        private System.Windows.Forms.Label lblCola2;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnPasar;
        private System.Windows.Forms.TextBox txtDato;
        private System.Windows.Forms.DataGridView dgvCola1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Datos1;
        private System.Windows.Forms.DataGridView dgvCola2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Datos2;
    }
}

