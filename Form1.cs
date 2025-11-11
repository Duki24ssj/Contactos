using Microsoft.VisualBasic;
using System.Data;
using System.DirectoryServices.ActiveDirectory;

namespace ControlInventario
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> dicInventario = new Dictionary<string, string>();
        DataTable tablaDic = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Mostrar()
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //validar 
            if (string.IsNullOrEmpty(txtclave.Text)  && string.IsNullOrEmpty(txtnombre.Text))
            {
                MessageBox.Show("Introduzca el codigo o el nombre del producto");
                return;
            }
       
                string codigo = txtclave.Text;
                string nombre = txtnombre.Text;
            bool existe = dicInventario.ContainsKey(nombre);
            if (existe)
            {
                MessageBox.Show("El codigo del producto ya existe");
                txtclave.Clear();
                return;
            }
                dicInventario.Add(codigo, nombre);
                MessageBox.Show("Producto agregado al inventario");
                txtclave.Clear();
                txtnombre.Clear();
            Actualizar(dicInventario);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
          
            string codigo = Interaction.InputBox("Introduzca el código ", "Actualizar");
            bool existe = dicInventario.ContainsKey(codigo);
            if (existe)
            {
                string nuevoNombre = Interaction.InputBox("Introduzca el nuevo nombre del producto ", "Actualizar");
                dicInventario[codigo] = nuevoNombre;
                MessageBox.Show("Producto actualizado correctamente.");
                Actualizar(dicInventario);
            }
            else
            {
                MessageBox.Show("El producto no se encuentra.");
            }

        
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = Interaction.InputBox("Introduzca el codigo", "Eliminar");
            bool existe = dicInventario.ContainsKey(codigo);
            if (existe)
            {
                string nombre = dicInventario[codigo];
                MessageBox.Show($"Producto eliminado: {nombre}");
                dicInventario.Remove(codigo);
                Actualizar(dicInventario);
            }
            else
            {
                MessageBox.Show("El producto no se encuentra");
            }

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigo = Interaction.InputBox("Introduzca el codigo", "Buscar");
            bool existe = dicInventario.ContainsKey(codigo);
            if (existe)
            {
                string nombre = dicInventario[codigo];
                MessageBox.Show($"Producto encontrado: {nombre}");
            }
            else
            {
                MessageBox.Show("El producto no se encuentra");
            }
        }
        private void Actualizar( Dictionary <string, string> inventario)
        {
            tablaDic.Clear();
            tablaDic.Columns.Clear();
            tablaDic.Columns.Add("Codigo", typeof(string));
            tablaDic.Columns.Add("Producto", typeof(string));
            foreach (KeyValuePair<string, string> producto in inventario)
            {
                tablaDic.Rows.Add(producto.Key, producto.Value);
            }
            dataGridView1.DataSource = tablaDic;
        }
    }
}
