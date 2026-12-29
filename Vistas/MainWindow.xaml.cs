using AgendaWpfApp.Controladores;
using AgendaWpfApp.Modelos;
using Microsoft.Win32; 
using System.Windows; 

namespace AgendaWpfApp
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    { 
        private ContactoControlador controlador;
        private int indiceEdicion = -1; // -1 significa que no estamos editando

        public MainWindow()
        {
            InitializeComponent();
            controlador = new ContactoControlador();
        }

        private void ActualizarVista()
        {
            dgContactos.ItemsSource = null;
            dgContactos.ItemsSource = controlador.ObtenerTodos();
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Nombre y Teléfono son obligatorios.");
                return;
            }

            Contacto nuevo = new Contacto
            {
                Nombre = txtNombre.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                Facebook = txtFacebook.Text,
                Instagram = txtInstagram.Text
            };

            if (controlador.Agregar(nuevo))
            {
                ActualizarVista();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error: El número de teléfono ya existe en la agenda.");
            }
        }

        private void BtnPrepararEdicion_Click(object sender, RoutedEventArgs e)
        {
            // 1. Verificar si hay algo seleccionado
            indiceEdicion = dgContactos.SelectedIndex;
            if (indiceEdicion == -1)
            {
                MessageBox.Show("Por favor, selecciona un contacto de la lista para editar.");
                return;
            }

            // 2. Obtener el objeto seleccionado
            Contacto seleccionado = (Contacto)dgContactos.SelectedItem;

            // 3. Cargar los datos en los TextBox
            txtNombre.Text = seleccionado.Nombre;
            txtTelefono.Text = seleccionado.Telefono;
            txtCorreo.Text = seleccionado.Correo;
            txtFacebook.Text = seleccionado.Facebook;
            txtInstagram.Text = seleccionado.Instagram;

            // 4. CAMBIAR ESTADO DE LA INTERFAZ  
            btnAgregar.Visibility = Visibility.Collapsed;  
            btnGuardar.Visibility = Visibility.Visible;    
            btnCancelar.Visibility = Visibility.Visible;   

            txtTelefono.IsEnabled = false; // Bloquea el teléfono para que no lo cambien (es el ID)
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Resetear el índice
            indiceEdicion = -1;

            // 2. Limpiar los campos
            LimpiarFormulario();

            // 3. RESTAURAR ESTADO DE LA INTERFAZ
            btnAgregar.Visibility = Visibility.Visible;     
            btnGuardar.Visibility = Visibility.Collapsed;  
            btnCancelar.Visibility = Visibility.Collapsed;  

            txtTelefono.IsEnabled = true; // Habilita el teléfono para nuevos registros
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            Contacto editado = new Contacto
            {
                Nombre = txtNombre.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                Facebook = txtFacebook.Text,
                Instagram = txtInstagram.Text
            };

            controlador.Actualizar(indiceEdicion, editado);
            ActualizarVista();
            BtnCancelar_Click(null, null); // Resetear formulario
        }
         
        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgContactos.SelectedIndex != -1)
            {
                controlador.Eliminar(dgContactos.SelectedIndex);
                ActualizarVista();
            }
        }

        private void BtnExportar_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON|*.json" };
            if (sfd.ShowDialog() == true) controlador.Exportar(sfd.FileName);
        }

        private void BtnImportar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON|*.json" };
            if (ofd.ShowDialog() == true)
            {
                controlador.Importar(ofd.FileName);
                ActualizarVista();
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear(); txtTelefono.Clear(); txtCorreo.Clear();
            txtFacebook.Clear(); txtInstagram.Clear();
        }
    }
}
