namespace ControlInventario
{
    partial class Contactos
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
            txtNombre = new TextBox();
            label2 = new Label();
            dgvContactos = new DataGridView();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnBuscar = new Button();
            btnAgregar = new Button();
            txtTelefono = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvContactos).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(180, 41);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(162, 23);
            txtNombre.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 23);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 16;
            label2.Text = "Nombre completo";
            // 
            // dgvContactos
            // 
            dgvContactos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContactos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvContactos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContactos.Location = new Point(12, 70);
            dgvContactos.Name = "dgvContactos";
            dgvContactos.Size = new Size(330, 198);
            dgvContactos.TabIndex = 15;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(348, 223);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 45);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar contacto";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(348, 172);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 45);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar contacto";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(348, 121);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 45);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar contacto";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(348, 70);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 45);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "Agregar contacto";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(12, 41);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(162, 23);
            txtTelefono.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 9;
            label1.Text = "Telefono";
            // 
            // Contactos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(438, 283);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(dgvContactos);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(txtTelefono);
            Controls.Add(label1);
            Name = "Contactos";
            Text = "Contactos";
            Load += Contactos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContactos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private Label label2;
        private DataGridView dgvContactos;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnBuscar;
        private Button btnAgregar;
        private TextBox txtTelefono;
        private Label label1;
    }
}