namespace archivosindex
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDatos = new DataGridView();
            dgvPropiedades = new DataGridView();
            btnCargarIndice = new Button();
            btnGuardar = new Button();
            btnBorrar = new Button();
            btnCopiar = new Button();
            btnRenombrar = new Button();
            btnLimpiar = new Button();
            btnVerPropiedades = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(26, 65);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(503, 245);
            dgvDatos.TabIndex = 0;
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(535, 65);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.RowHeadersWidth = 51;
            dgvPropiedades.Size = new Size(208, 245);
            dgvPropiedades.TabIndex = 1;
            // 
            // btnCargarIndice
            // 
            btnCargarIndice.Location = new Point(38, 352);
            btnCargarIndice.Name = "btnCargarIndice";
            btnCargarIndice.Size = new Size(130, 29);
            btnCargarIndice.TabIndex = 2;
            btnCargarIndice.Text = "Cargar Archivo";
            btnCargarIndice.UseVisualStyleBackColor = true;
            btnCargarIndice.Click += btnCargarIndice_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(38, 317);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(130, 29);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar Archivo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(183, 316);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(130, 29);
            btnBorrar.TabIndex = 4;
            btnBorrar.Text = "Eliminar Archivo";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBuscar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(183, 350);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(130, 29);
            btnCopiar.TabIndex = 5;
            btnCopiar.Text = "Copiar Archivo";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Location = new Point(335, 315);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(148, 32);
            btnRenombrar.TabIndex = 6;
            btnRenombrar.Text = "Renombrar Archivo";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(335, 347);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(148, 32);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar Archivo";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnVerPropiedades
            // 
            btnVerPropiedades.Location = new Point(535, 312);
            btnVerPropiedades.Name = "btnVerPropiedades";
            btnVerPropiedades.Size = new Size(208, 32);
            btnVerPropiedades.TabIndex = 8;
            btnVerPropiedades.Text = "Ver Propiedades";
            btnVerPropiedades.UseVisualStyleBackColor = true;
            btnVerPropiedades.Click += btnVerPropiedades_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVerPropiedades);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRenombrar);
            Controls.Add(btnCopiar);
            Controls.Add(btnBorrar);
            Controls.Add(btnGuardar);
            Controls.Add(btnCargarIndice);
            Controls.Add(dgvPropiedades);
            Controls.Add(dgvDatos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDatos;
        private DataGridView dgvPropiedades;
        private Button btnCargarIndice;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnCopiar;
        private Button btnRenombrar;
        private Button btnLimpiar;
        private Button btnVerPropiedades;
    }
}
