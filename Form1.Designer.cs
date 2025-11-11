namespace ControlInventario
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
            label1 = new Label();
            txtclave = new TextBox();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            txtnombre = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(114, 15);
            label1.TabIndex = 0;
            label1.Text = "Codigo de producto";
            // 
            // txtclave
            // 
            txtclave.Location = new Point(12, 37);
            txtclave.Name = "txtclave";
            txtclave.Size = new Size(162, 23);
            txtclave.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(348, 66);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 45);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar producto";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(348, 219);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 45);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar producto";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(348, 117);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 45);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar producto";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(348, 168);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 45);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar producto";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(330, 198);
            dataGridView1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 19);
            label2.Name = "label2";
            label2.Size = new Size(122, 15);
            label2.TabIndex = 7;
            label2.Text = "Nombre del producto";
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(180, 37);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(162, 23);
            txtnombre.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 273);
            Controls.Add(txtnombre);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(txtclave);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtclave;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dataGridView1;
        private Label label2;
        private TextBox txtnombre;
    }
}
