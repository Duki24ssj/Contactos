using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlInventario
{
    public partial class Contactos : Form
    {
        Dictionary<string, string> dicContactos = new Dictionary<string, string>();
        DataTable tablaContactos = new DataTable();

        // Variables de control para el modo edición
        bool modoEdicion = false;
        string telefonoOriginal = "";
        public Contactos()
        {
            InitializeComponent();
        }

        private void Contactos_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string telefono = txtTelefono.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            // Validar campos vacíos
            if (string.IsNullOrEmpty(telefono) || string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Debe ingresar el teléfono y el nombre del contacto.");
                return;
            }

            // Validar duplicado
            if (dicContactos.ContainsKey(telefono))
            {
                MessageBox.Show("Este número de teléfono ya está registrado.");
                return;
            }

            // Agregar al diccionario
            dicContactos.Add(telefono, nombre);
            MessageBox.Show("Contacto agregado correctamente.");

            ActualizarTabla(dicContactos);
            txtTelefono.Clear();
            txtNombre.Clear();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string telefono = Interaction.InputBox("Ingrese el número de teléfono a buscar:", "Buscar contacto");

            if (dicContactos.ContainsKey(telefono))
            {
                string nombre = dicContactos[telefono];
                MessageBox.Show($"Contacto encontrado:\nNombre: {nombre}");
            }
            else
            {
                MessageBox.Show("No se encontró ningún contacto con ese número.");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Si NO estamos en modo edición (modoEdicion = false),
            // significa que es la primera vez que el usuario presiona el botón "Actualizar".
            if (!modoEdicion)
            {
                // Se abre una pequeña ventana de entrada (InputBox)
                // para que el usuario escriba el número de teléfono que quiere actualizar.
                string telefono = Interaction.InputBox("Ingrese el número de teléfono a actualizar:", "Buscar contacto");

                // Si el usuario presiona "Cancelar" o deja vacío el campo, se sale del proceso.
                if (string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("Operación cancelada.");
                    return; // Detiene la ejecución del método
                }

                // Se verifica si el número de teléfono existe en el diccionario.
                if (dicContactos.ContainsKey(telefono))
                {
                    // Si existe, se obtiene el nombre asociado a ese teléfono.
                    string nombre = dicContactos[telefono];

                    // Se muestra un mensaje con la información actual del contacto.
                    MessageBox.Show($"Contacto encontrado:\nNombre actual: {nombre}");

                    // Se cargan los datos encontrados en los TextBox del formulario
                    // para que el usuario pueda editarlos directamente.
                    txtTelefono.Text = telefono;
                    txtNombre.Text = nombre;

                    // Se guarda el número de teléfono original en una variable global.
                    // Esto sirve para saber qué clave (Key) modificar después.
                    telefonoOriginal = telefono;

                    // Se activa el modo edición, indicando que la próxima vez
                    // que se presione el botón, se guardarán los cambios.
                    modoEdicion = true;

                    // Se cambia el texto del botón de "Actualizar" a "Guardar cambios"
                    // para indicar visualmente al usuario que ahora puede confirmar la edición.
                    btnActualizar.Text = "Guardar cambios";

                    // Se muestra un mensaje explicativo al usuario.
                    MessageBox.Show("Modifique los datos en los cuadros de texto y vuelva a presionar 'Guardar cambios'.");
                }
                else
                {
                    // Si el número no existe en el diccionario, se notifica al usuario.
                    MessageBox.Show("No se encontró ningún contacto con ese número.");
                }
            }
            else
            {
                // Si estamos en modo edición (modoEdicion = true),
                // significa que el usuario ya editó los campos y ahora quiere guardar los cambios.

                // Antes de guardar, se pregunta si desea guardar o cancelar:
                DialogResult respuesta = MessageBox.Show(
                    "¿Desea guardar los cambios realizados?",
                    "Confirmar actualización",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                // Si el usuario presiona "Cancelar", se aborta todo sin modificar nada.
                if (respuesta == DialogResult.Cancel)
                {
                    MessageBox.Show("Edición cancelada, no se realizaron cambios.");
                    return;
                }

                // Si el usuario presiona "No", se sale del modo edición sin guardar.
                if (respuesta == DialogResult.No)
                {
                    modoEdicion = false;          // vuelve al modo normal
                    telefonoOriginal = "";        // se limpia la variable
                    btnActualizar.Text = "Actualizar"; // se restaura el texto del botón
                    txtTelefono.Clear();          // se limpian los campos
                    txtNombre.Clear();
                    MessageBox.Show("Los cambios no se guardaron.");
                    return; // termina el método sin modificar el diccionario
                }

                // Si llega aquí, significa que el usuario presionó "Sí" (quiere guardar los cambios).

                // Se obtienen los nuevos valores desde los TextBox.
                string nuevoTelefono = txtTelefono.Text.Trim();
                string nuevoNombre = txtNombre.Text.Trim();

                // Validación: si alguno de los campos está vacío, se muestra un mensaje y se cancela la acción.
                if (string.IsNullOrEmpty(nuevoTelefono) || string.IsNullOrEmpty(nuevoNombre))
                {
                    MessageBox.Show("El número de teléfono y el nombre no pueden quedar vacíos.");
                    return; // se detiene la ejecución del método
                }

                // Validación: si el usuario cambió el número de teléfono,
                // se revisa que el nuevo número no exista ya en el diccionario para evitar duplicados.
                if (nuevoTelefono != telefonoOriginal && dicContactos.ContainsKey(nuevoTelefono))
                {
                    MessageBox.Show("El nuevo número de teléfono ya existe en los contactos.");
                    return;
                }

                // Actualización real del contacto:
                // Se elimina la entrada vieja (la del teléfono original)...
                dicContactos.Remove(telefonoOriginal);

                // ...y se agrega una nueva con el número y nombre actualizados.
                dicContactos.Add(nuevoTelefono, nuevoNombre);

                // Se informa al usuario que la actualización fue exitosa.
                MessageBox.Show("Contacto actualizado correctamente.");

                // Se restablece el estado del formulario:
                // Vuelve a modo normal (ya no estamos editando).
                modoEdicion = false;

                // Se limpia la variable que guardaba el teléfono original.
                telefonoOriginal = "";

                // Se restaura el texto del botón a "Actualizar".
                btnActualizar.Text = "Actualizar";

                // Se actualiza la tabla (DataGridView) para mostrar los cambios en pantalla.
                ActualizarTabla(dicContactos);

                // Se limpian los cuadros de texto para dejar el formulario listo para otra acción.
                txtTelefono.Clear();
                txtNombre.Clear();
            }



        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string telefono = Interaction.InputBox("Ingrese el número de teléfono a eliminar:", "Eliminar contacto");

            if (dicContactos.ContainsKey(telefono))
            {
                string nombre = dicContactos[telefono];
                dicContactos.Remove(telefono);
                MessageBox.Show($"Contacto eliminado: {nombre}");
                ActualizarTabla(dicContactos);
            }
            else
            {
                MessageBox.Show("No se encontró ningún contacto con ese número.");
            }
        }
        private void ActualizarTabla(Dictionary<string, string> inventario)
        {
            tablaContactos.Clear();
            tablaContactos.Columns.Clear();
            tablaContactos.Columns.Add("Telefono", typeof(string));
            tablaContactos.Columns.Add("Nombre", typeof(string));
            foreach (KeyValuePair<string, string> producto in inventario)
            {
                tablaContactos.Rows.Add(producto.Key, producto.Value);
            }
            dgvContactos.DataSource = tablaContactos;
        }
    }
}
